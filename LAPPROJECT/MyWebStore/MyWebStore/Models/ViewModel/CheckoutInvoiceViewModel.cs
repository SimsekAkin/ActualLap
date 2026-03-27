namespace MyWebStore.Models.ViewModel;

public class CheckoutInvoiceViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;

    public List<CartItem> Items { get; set; } = [];
    public decimal Total { get; set; }
}
