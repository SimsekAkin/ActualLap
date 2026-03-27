using MyWebStore.Models;

namespace MyWebStore.Repositories.UserRepo;

public interface IUserRepository
{
    Task AddUserAsync(User user);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task DeleteUserByIdAsync(int id);
    Task<User?> GetUserByIdAsync(int id);
    Task UpdateUserAsync(User user);
    Task<User?> GetUserByEmailAsync(string email);
}