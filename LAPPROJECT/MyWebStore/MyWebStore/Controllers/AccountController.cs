using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models.ViewModel;
using MyWebStore.Services.Auth;

namespace MyWebStore.Controllers;

/// <summary>
/// The AccountController is responsible for handling user authentication and account management functionalities in the web store.
/// It provides actions for user login, logout, and registration, and manages user sessions using HTTP context.
/// </summary>
public class AccountController : Controller
{
    private readonly IUserService _userService;

    public AccountController(IUserService userService)
    {
        _userService = userService;
    }

    // The Login action method displays the login form to the user.
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // The Login action method processes the login form submission, validates the user credentials, and manages the user session upon successful login.
    [HttpPost]
    [ValidateAntiForgeryToken]//this attribute is used to prevent Cross-Site Request Forgery (CSRF) attacks by ensuring that the form submission is coming from the same site
                              // and not from a malicious third-party site.
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        bool loginResult = await _userService.LoginAsync(model);
        if (!loginResult)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        TempData["AccountMessage"] = "Logged in successfully.";
        return RedirectToAction("Index", "Home");
    }

    // The Logout action method clears the user session and redirects to the home page with a logout success message.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("CurrentUserId");
        TempData["AccountMessage"] = "Logged out successfully.";
        return RedirectToAction("Index", "Home");
    }

    // The Register action method displays the registration form to the user.
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // The Register action method processes the registration form submission, validates the user input, and creates a new user account upon successful validation.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        bool registerResult = await _userService.RegisterAsync(model);
        if (!registerResult)
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already in use.");
            return View(model);
        }

        TempData["AccountMessage"] = "Account created successfully.";
        return RedirectToAction("Index", "Home");
    }
}