using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models.ViewModel;
using MyWebStore.Services.Auth;

namespace MyWebStore.Controllers;

/// <summary>
/// Handles user login, logout, and registration.
/// Delegates credential logic to <see cref="IUserService"/> and stores session markers on success.
/// </summary>
public class AccountController : Controller
{
    private readonly IUserService _userService; // Service that handles credential validation and user creation.

    public AccountController(IUserService userService)
    {
        _userService = userService; 
    }

    // GET: renders the login form.
    [HttpGet]
    public IActionResult Login()
    {
        return View(); // Returns Views/Account/Login.cshtml with an empty LoginViewModel.
    }

    // POST: validates credentials via IUserService; on success writes session and redirects home.
    // If validation fails, it redisplays the form with an error message.
    [HttpPost]
    [ValidateAntiForgeryToken]// This attribute ensures that the form submission includes a valid anti-forgery token, which helps protect against 
    // Cross-Site Request Forgery (CSRF) attacks. It checks that the token generated when the form was rendered matches the token submitted with the form data.
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)                          // Check [Required] and [EmailAddress] annotations.
        {
            return View(model);                           // Redisplay the form with validation error messages.
        }

        bool loginResult = await _userService.LoginAsync(model); // Verify email+password; writes session keys on success.
        if (!loginResult)                                 // Returns false when credentials don't match.
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password."); // Generic error — not tied to a specific field.
            return View(model);                           // Let the user try again.
        }

        TempData["AccountMessage"] = "Logged in successfully."; // TempData survives one redirect
        return RedirectToAction("Index", "Home");          // Send user to the homepage after successful login.
    }

    // POST: removes session keys so the user is treated as a guest on next request.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("CurrentUserId");    // Removes the stored user ID — next request is treated as guest.
        HttpContext.Session.Remove("CurrentUserRole");  // Removes the role key — hides admin sidebar 
        TempData["AccountMessage"] = "Logged out successfully."; // Inform user they have logged out.
        return RedirectToAction("Index", "Home");// Redirect to homepage
    }

    // GET: renders the registration form.
    [HttpGet]
    public IActionResult Register()
    {
        return View(); // Returns Views/Account/Register.cshtml with an empty RegisterViewModel.
    }

    // POST: creates a new user via IUserService; rejects duplicate emails with a model error.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)                          // Runs all [Required], [Phone], [StringLength] etc. checks.
        {
            return View(model);                           // Redisplay form so the user can fix their input
        }

        bool registerResult = await _userService.RegisterAsync(model); // Hashes password with BCrypt and inserts a new User row.
        if (!registerResult)                              // Returns false when the email is already taken.
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already in use."); // Error shown next to the Email field.
            return View(model);// Let the user choose a different email with same register page
        }

        TempData["AccountMessage"] = "Account created successfully."; // Inform user they can now log in with their new account
        return RedirectToAction("Index", "Home");          // Redirect to home; user can now log in
    }
}