using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;
/// <summary>
/// Represents fields required for account registration.
/// Inherits Email and Password fields from <see cref="LoginViewModel"/>.
/// </summary>
public class RegisterViewModel:LoginViewModel
{
    [Display(Name = "Full Name")]
    [Required(ErrorMessage = "Full name is required.")]
    public string UserName { get; set; } = string.Empty; // User display name.

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty; // Password confirmation.

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
    public string Address { get; set; } = string.Empty; // Default billing/profile address.

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string PhoneNumber { get; set; } = string.Empty; // Contact phone.
}