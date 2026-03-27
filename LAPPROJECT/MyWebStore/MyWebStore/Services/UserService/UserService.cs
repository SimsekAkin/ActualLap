using MyWebStore.Models;
using MyWebStore.Repositories.UserRepo;


/// <summary>
/// The UserService class implements the IUserService interface and provides methods for user authentication and registration.
/// It interacts with the IUserRepository to perform database operations related to user management and uses HTTP context to manage user sessions. 
/// </summary>
namespace MyWebStore.Services.Auth;
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger, AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _logger = logger;
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    // The LoginAsync method validates user credentials and manages the user session upon successful login.
    public async Task<bool> LoginAsync(LoginViewModel model)
    {
        try
        {
            User? user = await _userRepository.GetUserByEmailAsync(model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                _logger.LogInformation("Login failed. Invalid credentials for email {Email}.", model.Email);
                return false;
            }

            if (_httpContextAccessor.HttpContext == null)// This check ensures that there is an active HTTP context available before attempting to set session data. 
            {
                throw new InvalidOperationException("No active HTTP context is available for login session handling.");
            }

            _httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);//adds the user's ID to the session
            _httpContextAccessor.HttpContext.Session.SetString("CurrentUserRole", user.IsAdmin ? "Admin" : "User");//adds the user's role to the session (optional, but can be useful for displaying user information in the UI)
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during login for email {Email}.", model.Email);
            throw;
        }
    }

    // The RegisterAsync method validates user input, creates a new user account, and manages the user session upon successful registration.
    public async Task<bool> RegisterAsync(RegisterViewModel model)
    {
        try
        {
            User? existingUser = await _userRepository.GetUserByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return false;
            }

            User user = new()
            {
                Username = model.UserName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                IsAdmin = false, //if we add IsAdmin to RegisterViewModel, we can set this value based on the user's selection during registration.like model.IsAdmin
                Email = model.Email,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber
            };

            await _userRepository.AddUserAsync(user);

            if (_httpContextAccessor.HttpContext == null)
            {
                throw new InvalidOperationException("No active HTTP context is available for registration session handling.");
            }

            _httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);//adds the user's ID to the session
            //if admin login is not necessary , then don't add the user's role to the session. If role is added in session, with logout it should be deleted from session as well.
           // _httpContextAccessor.HttpContext.Session.SetString("CurrentUserRole", user.IsAdmin ? "Admin" : "User");//adds the user's role to the session (optional, but can be useful for displaying user information in the UI)
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during registration for email {Email}.", model.Email);
            throw;
        }
    }
}