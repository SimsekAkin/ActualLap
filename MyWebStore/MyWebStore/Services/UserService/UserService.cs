using MyWebStore.Models;
using MyWebStore.Repositories.UserRepo;


/// <summary>
/// Business-logic layer for authentication and account creation.
/// Sits between AccountController and UserRepository:
/// the controller handles HTTP, this service handles rules, the repository handles DB.
/// </summary>
namespace MyWebStore.Services.Auth;
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;        // Data access for User rows.
    private readonly ILogger<UserService> _logger;           // Error logging.
    private readonly AppDbContext _context;                  // Direct DB context (available if needed for transactions).
    private readonly IHttpContextAccessor _httpContextAccessor; // Provides access to the current HTTP session.

    public UserService(IUserRepository userRepository, ILogger<UserService> logger, AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _logger = logger;
        _context = context;
        _httpContextAccessor = httpContextAccessor; 
    }

    // Verifies email + password, then writes session keys. Returns false on bad credentials.
    public async Task<bool> LoginAsync(LoginViewModel model)
    {
        try
        {
            User? user = await _userRepository.GetUserByEmailAsync(model.Email); // Look up by email first.
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))//if user is not found or password doesn't match the stored hash
            // BCrypt.Verify rehashes the submitted password and compares it to the stored hash — plain-text is never stored.
            {
                _logger.LogInformation("Login failed. Invalid credentials for email {Email}.", model.Email);
                return false; // Controller will show a generic "Invalid email or password" error.
            }

            if (_httpContextAccessor.HttpContext == null) // Guard: HttpContext is null outside a real HTTP request (e.g. unit tests).
            {
                throw new InvalidOperationException("No active HTTP context is available for login session handling.");
            }

            _httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);                          // Used by CartController and CheckoutController to identify the logged-in user.
            _httpContextAccessor.HttpContext.Session.SetString("CurrentUserRole", user.IsAdmin ? "Admin" : "User"); // Used by _Layout to show/hide the admin sidebar.
            return true; // Controller redirects to Home/Index on true as logged in user.
        }
        catch (Exception ex)// Catch any unexpected exceptions, log them, and re-throw so the controller can handle them (e.g. show an error page
        {
            _logger.LogError(ex, "An error occurred during login for email {Email}.", model.Email);
            throw;
        }
    }

    // Creates a new User row (with hashed password) and immediately logs the new user in via session.
    public async Task<bool> RegisterAsync(RegisterViewModel model)
    {
        try
        {
            User? existingUser = await _userRepository.GetUserByEmailAsync(model.Email);//retrieves a user by email to check for duplicates before registration
            if (existingUser != null) 
            {// If a user with the same email already exists, we should not allow registration to proceed.
                return false; // Duplicate email — controller adds a field-level ModelState error.
            }

            User user = new()// Create a new User entity with the provided registration details if the email is not already registered.
            {
                Username = model.UserName,// The username is stored 
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password), // One-way hash; original password is never persisted.
                IsAdmin = false,   // All self-registered users are regular users; admin accounts are created via seed data.
                Email = model.Email,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber
            };

            await _userRepository.AddUserAsync(user); // INSERT into Users table; user.Id is populated after this call.

            if (_httpContextAccessor.HttpContext == null)
            {
                throw new InvalidOperationException("No active HTTP context is available for registration session handling.");
            }

            _httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);                          // Log the new user in automatically after registration.
            _httpContextAccessor.HttpContext.Session.SetString("CurrentUserRole", user.IsAdmin ? "Admin" : "User"); // Always "User" for self-registered accounts.
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during registration for email {Email}.", model.Email);
            throw;
        }
    }
}