using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;
/// <summary>
/// Represents the data required for a user to log in.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Email name is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]// This attribute specifies that the input should be treated as a password
    //[StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    //This attribute enforces a minimum length of 6 characters for the password and a maximum length of 100 characters.
    public string Password { get; set; } = string.Empty;
}