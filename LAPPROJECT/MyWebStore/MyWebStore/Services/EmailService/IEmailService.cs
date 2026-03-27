using MyWebStore.Models.ViewModel;

namespace MyWebStore.Services.EmailService;

public interface IEmailService
{
    Task SendInvoiceEmailAsync(CheckoutInvoiceViewModel invoice);
}
