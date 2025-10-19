using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Core.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.Interfaces;
using System.Collections.Concurrent;

namespace Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<User> _passwordHasher;

        private readonly ConcurrentDictionary<string, int> _failedLoginAttempts = new();
        private readonly ConcurrentDictionary<string, bool> _revokedTokens = new();

        private const int MaxFailedAttempts = 5;

        public AuthService(IUserRepository userRepository, IConfiguration configuration, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
        }

        public async Task<string> AuthenticateAsync(string username, string password)
        {
            if (_failedLoginAttempts.TryGetValue(username, out int failCount) && failCount >= MaxFailedAttempts)
            {
                throw new InvalidOperationException("Account locked. Too many failed login attempts.");
            }

            var user = await _userRepository.GetByUsernameAsync(username);
            if (user == null)
            {
                await RegisterFailedAttemptAsync(username);
                throw new UnauthorizedAccessException("Invalid login or password.");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verificationResult == PasswordVerificationResult.Failed)
            {
                await RegisterFailedAttemptAsync(username);
                throw new UnauthorizedAccessException("Invalid login or password.");
            }

            ClearFailedAttempts(username);

            return GenerateJwtToken(user);
        }

        private async Task RegisterFailedAttemptAsync(string username)
        {
            _failedLoginAttempts.AddOrUpdate(username, 1, (_, oldCount) => oldCount + 1);

            if (_failedLoginAttempts.TryGetValue(username, out int count) && count > 3)
            {
                int delayMs = (count - 3) * 1000;
                await Task.Delay(delayMs);
            }
        }

        private void ClearFailedAttempts(string username)
        {
            _failedLoginAttempts.TryRemove(username, out _);
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public Task LogoutAsync(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                _revokedTokens.TryAdd(token, true);
            }
            return Task.CompletedTask;
        }

        public Task<bool> IsTokenRevokedAsync(string token)
        {
            return Task.FromResult(_revokedTokens.ContainsKey(token));
        }
    }
}
