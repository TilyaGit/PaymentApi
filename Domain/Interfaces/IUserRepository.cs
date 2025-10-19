using Core.Models;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(int id);
    Task AddUserAsync(User user);
    Task SaveUserAsync(User user);
}
