using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.UserRepo;

public class UserRepository:IUserRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(AppDbContext context, ILogger<UserRepository> logger)
    {
        _context=context;
        _logger=logger;
    }

    // Adds a new user to the database asynchronously.
    public async Task AddUserAsync(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while adding a new user.");
            throw;
        }
    }

    // Retrieves a user by its ID from the database asynchronously.
    public async Task<User?> GetUserByIdAsync(int id)
    {
        try
        {
            return await _context.Users.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"An error occurred while retrieving user with ID {UserId}.", id);
            throw;
        }
    }

    // Updates an existing user in the database asynchronously.
    public async Task UpdateUserAsync(User user)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while updating user with ID {UserId}.", user.Id);
            throw;
        }
    }
    
    // Deletes a user by its ID from the database asynchronously.
    public async Task DeleteUserByIdAsync(int id)
    {
        try
        {
            User? user=await _context.Users.FindAsync(id);
            if(user!=null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while deleting user with ID {UserId}.",id);
            throw;
        }
    }

    // Retrieves all users from the database asynchronously.
    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        try
        {
            return await _context.Users.AsNoTracking().ToListAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while retrieving users.");
            throw;
        }
    }

    // Retrieves a user by its email from the database asynchronously.
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(user=>user.Email==email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving user with email {UserEmail}.", email);
            throw;
        }
    }
}