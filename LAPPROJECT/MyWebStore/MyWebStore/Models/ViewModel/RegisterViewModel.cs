using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;
public class RegisterViewModel:LoginViewModel
{
    [Display(Name = "Full Name")]// This will be the label for the input field in the registration form
    [Required(ErrorMessage = "Full name is required.")]
    //[StringLength(50,MinimumLength =2 , ErrorMessage = "User name cannot exceed 50 characters.")]  //max length=50, min length=2 min can be neglected if we want to allow single character user names
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
    [Required(ErrorMessage = "Address is required.")]
     [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
    public string Address { get; set; } = string.Empty;
    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string PhoneNumber { get; set; } = string.Empty;

   /* [Required(ErrorMessage = "Role is required.")]
    public bool IsAdmin { get; set; } = false;// Default to false for regular users, can be set to true for admin users--// this can be added to the registration form 
    // if we want to allow users to register as admins. And if we need login for admins.   */
}