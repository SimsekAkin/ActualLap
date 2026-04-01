using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;

/// <summary>
/// Represents user input on the checkout form.
/// Validation attributes enforce required fields and input format.
/// </summary>
public class CheckoutViewModel
{
    [Required]
    public string FullName { get; set; } = string.Empty; // Customer full name shown on invoice.

    [Required]
    public string BillingAddress { get; set; } = string.Empty; // Main billing address entered by customer.

    public bool UseDifferentShippingAddress { get; set; } // True when customer wants a separate delivery address.

    public string ShippingAddress { get; set; } = string.Empty; // Optional alternate shipping address.

    [Required]
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty; // Contact email used on invoice.

    [Required]
    public string PhoneNumber { get; set; } = string.Empty; // Contact phone number.

    [Required]
    public string PaymentMethod { get; set; } = "Invoice"; // Chosen payment option (selection only in this project).
}
