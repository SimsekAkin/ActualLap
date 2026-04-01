using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;
/// <summary>
/// Represents the data required for a user to log in.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Email name is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty; // Login email.

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)] // Render as password field in UI.
    public string Password { get; set; } = string.Empty; // Plain-text input; compared against stored hash.
}