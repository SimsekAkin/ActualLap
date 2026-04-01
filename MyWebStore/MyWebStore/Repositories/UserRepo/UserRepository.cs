using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.UserRepo;

/// <summary>
/// Concrete EF Core implementation of <see cref="IUserRepository"/>.
/// All write operations call SaveChangesAsync; read operations use AsNoTracking where applicable.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;               // EF Core DB context — injected by DI.
    private readonly ILogger<UserRepository> _logger;    // Used to record errors without swallowing exceptions.

    public UserRepository(AppDbContext context, ILogger<UserRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Inserts a new User row and persists it immediately.
    public async Task AddUserAsync(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);  // Stages the new entity for INSERT.
            await _context.SaveChangesAsync();     // Executes the INSERT against the SQLite file.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new user.");
            throw; // Re-throw so the service layer receives the exception.
        }
    }

    // Looks up a single user by primary key. Returns null when not found.
    public async Task<User?> GetUserByIdAsync(int id)
    {
        try
        {
            return await _context.Users.FindAsync(id); // FindAsync checks the EF change-tracker cache first, then hits the DB.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving user with ID {UserId}.", id);
            throw;
        }
    }

    // Finds a user by email address — used for login lookup and duplicate-email check during registration.
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            // FirstOrDefaultAsync returns null when no match; AsNoTracking keeps it read-only.
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Email == email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving user with email {UserEmail}.", email);
            throw;
        }
    }
}