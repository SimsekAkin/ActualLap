namespace MyWebStore.Models.ViewModel;

/// <summary>
/// Represents the finalized invoice snapshot rendered after checkout.
/// This keeps values stable even if product/user data changes later.
/// </summary>
public class CheckoutInvoiceViewModel
{
    public string FullName { get; set; } = string.Empty; // Customer full name shown on invoice header.
    public string BillingAddress { get; set; } = string.Empty; // Billing address captured at checkout time.
    public string ShippingAddress { get; set; } = string.Empty; // Delivery address captured at checkout time.
    public string EmailAddress { get; set; } = string.Empty; // Contact email shown for reference.
    public string PhoneNumber { get; set; } = string.Empty; // Contact phone shown for reference.
    public string PaymentMethod { get; set; } = string.Empty; // Selected payment method text.

    public DateTime InvoiceDate { get; set; } // Invoice creation date-time.
    public string InvoiceNumber { get; set; } = string.Empty; // Human-readable invoice identifier.

    public List<CartItem> Items { get; set; } = []; // Purchased line items snapshot.
    public decimal Total { get; set; } // Final invoice total amount.
}
