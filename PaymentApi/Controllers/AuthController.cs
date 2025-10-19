using Microsoft.AspNetCore.Mvc;
using Core.Interfaces;
using Core.DTOs;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/auth/")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDto)
        {
            var token = await _authService.AuthenticateAsync(loginDto.Username, loginDto.Password);
            if (token == null)
                return Unauthorized(new { Message = "Invalid username or password." });

            return Ok(new { Token = token });
        }

        [HttpPost("logout")]
        public IActionResult Logout([FromBody] string token)
        {
            _authService.LogoutAsync(token);
            return Ok(new { Message = "Logged out successfully." });
        }
    }
}
