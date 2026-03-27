using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;

public class CheckoutViewModel
{
    public bool UseSavedProfile { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string PaymentMethod { get; set; } = "Invoice";
}
