namespace Core.Interfaces
{
    public interface IAuthService
    {
        Task<string> AuthenticateAsync(string username, string password);
        Task LogoutAsync(string token);
        Task<bool> IsTokenRevokedAsync(string token);
    }
}
