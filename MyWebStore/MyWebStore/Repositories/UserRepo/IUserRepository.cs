using MyWebStore.Models;

namespace MyWebStore.Repositories.UserRepo;

/// <summary>
/// Defines the data-access contract for User operations.
/// Implemented by <see cref="UserRepository"/> which uses EF Core + SQLite.
/// </summary>
public interface IUserRepository
{
    /// <summary>Inserts a new user row into the database.</summary>
    Task AddUserAsync(User user);

    /// <summary>Returns the user with the given primary key, or null if not found.</summary>
    Task<User?> GetUserByIdAsync(int id);

    /// <summary>Returns the user whose email matches, or null. Used for login and duplicate-email checks.</summary>
    Task<User?> GetUserByEmailAsync(string email);
}