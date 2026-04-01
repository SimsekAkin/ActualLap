namespace MyWebStore.Services.Auth;

using MyWebStore.Models.ViewModel;

/// <summary>
/// Defines the business-logic contract for user authentication and registration.
/// Implemented by <see cref="UserService"/> which hashes passwords and manages session state.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Validates the submitted credentials. Writes session keys on success.
    /// Returns false when email is not found or password does not match.
    /// </summary>
    Task<bool> LoginAsync(LoginViewModel model);

    /// <summary>
    /// Creates a new user account with a BCrypt-hashed password and logs them in.
    /// Returns false when the email address is already registered.
    /// </summary>
    Task<bool> RegisterAsync(RegisterViewModel model);
}