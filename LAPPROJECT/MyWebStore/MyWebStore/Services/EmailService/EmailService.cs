using System.Net;
using System.Net.Mail;
using MyWebStore.Models.ViewModel;

/// <summary>
/// Service responsible for sending emails, such as invoice notifications to customers.
/// It uses SMTP settings defined in the application configuration to send emails.
/// </summary>
namespace MyWebStore.Services.EmailService;
public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // The SendInvoiceEmailAsync method constructs and sends an invoice email to the customer using the provided invoice details.
    public async Task SendInvoiceEmailAsync(CheckoutInvoiceViewModel invoice)
    {
        // Retrieve SMTP settings from configuration , from appsettings.json 
        string host = _configuration["Email:SmtpHost"] ?? string.Empty;
        string user = _configuration["Email:Username"] ?? string.Empty;
        string pass = _configuration["Email:Password"] ?? string.Empty;
        string from = _configuration["Email:From"] ?? user;

        int port = 587; // Default SMTP port for secure email submission
        _ = int.TryParse(_configuration["Email:Port"], out port);

        // This check ensures that the essential email settings are provided before attempting to send an email. If the SMTP host or sender email address is missing, it throws an exception to prevent further execution and provides a clear error message for configuration issues.
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from)) {
            throw new InvalidOperationException("Email settings are missing. Please configure Email:SmtpHost and Email:From.");
        }

        // Construct the email body with invoice details and send the email using SmtpClient.
        string body = $"Hello {invoice.FullName},\n\n" +
                      $"Your invoice has been created successfully.\n" +
                      $"Invoice Number: {invoice.InvoiceNumber}\n" +
                      $"Date: {invoice.InvoiceDate:g}\n" +
                      $"Total: {invoice.Total:C}\n\n" +
                      "Thank you for shopping with MyWebStore.";

        using var message = new MailMessage(from, invoice.EmailAddress)// The sender's email address is set to the value of "Email:From" from the configuration, or falls back to the SMTP username if "Email:From" is not specified. 
        {
            Subject = $"MyWebStore Invoice {invoice.InvoiceNumber}",
            Body = body,
            IsBodyHtml = false // Set to true if you want to send HTML formatted emails
        };

        using var client = new SmtpClient(host, port)//It enables SSL for secure email transmission and sets the credentials using the SMTP username and password from the configuration.
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(user, pass)
        };

        await client.SendMailAsync(message);
    }
}

// SINAV NOTU (mail istenmiyorsa):
// 1) Program.cs icindeki `builder.Services.AddScoped<IEmailService, EmailService>();` satirini kaldir.
// 2) CartController constructor'undan IEmailService bagimliligini kaldir.
// 3) CartController.SendEmail action'ini ve Invoice.cshtml icindeki "Send Email" formunu kaldir.
// 4) appsettings.json icindeki Email bolumunu sil (istege bagli ama temiz kalir).
// 5) Istersen Services/EmailService klasorunu tamamen silebilirsin.
