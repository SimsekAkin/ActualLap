using Microsoft.AspNetCore.Mvc;
using MyWebStore.Extensions;
using MyWebStore.Models.ViewModel;
using MyWebStore.Repositories.UserRepo;
using MyWebStore.Services.CartService;
using MyWebStore.Services.EmailService;

namespace MyWebStore.Controllers;

/// <summary>
/// The CartController manages the shopping cart functionality, including adding/removing items, adjusting quantities, and handling the checkout process. It interacts with the ICartService to manage cart operations, IUserRepository to retrieve user information for checkout, and IEmailService to send invoice emails after purchase. The controller also uses session storage to maintain cart state and pass invoice data between actions.
/// </summary>
public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;

    public CartController(ICartService cartService, IUserRepository userRepository, IEmailService emailService)
    {
        _cartService = cartService;
        _userRepository = userRepository;
        _emailService = emailService;
    }

    // The Index action method retrieves the current cart items from the session and returns them to the view.
    public IActionResult Index()
    {
        List<CartItem> cart = _cartService.GetCartItems();
        return View(cart);
    }

    // The Add action method adds the selected product to the cart and returns user to that product's details page.
    [HttpPost]
    public async Task<IActionResult> Add(int id)
    {
        await _cartService.AddToCartAsync(id);
        TempData["CartMessage"] = "Product added to cart.";

        return RedirectToAction("Details", "Home", new { id });
    }

    // The Remove, Increase, and Decrease action methods handle the respective cart operations 
    [HttpPost]
    public IActionResult Remove(int id)
    {
        _cartService.RemoveFromCart(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Increase(int id)
    {
        _cartService.IncreaseQuantity(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Decrease(int id)
    {
        _cartService.DecreaseQuantity(id);
        return RedirectToAction(nameof(Index));
    }

    // The Checkout action methods handle the display of the checkout form and the processing of the form submission for completing a purchase.
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        List<CartItem> cart = _cartService.GetCartItems();
        if (!cart.Any())
        {
            TempData["CartMessage"] = "Your cart is empty.";
            return RedirectToAction(nameof(Index));
        }

        CheckoutViewModel model = new();
        int? currentUserId = HttpContext.Session.GetInt32("CurrentUserId");

        if (currentUserId.HasValue)
        {
            User? user = await _userRepository.GetUserByIdAsync(currentUserId.Value);
            if (user != null)
            {
                model.UseSavedProfile = true;
                model.FullName = user.Username;
                model.Address = user.Address ?? string.Empty;
                model.EmailAddress = user.Email;
                model.PhoneNumber = user.PhoneNumber ?? string.Empty;
            }
        }

        return View(model);
    }

    // The Checkout POST action method validates the submitted checkout details, generates an invoice from the cart items,
    // and clears the cart upon successful checkout. It also handles the option to use saved profile information for the checkout process.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        List<CartItem> cart = _cartService.GetCartItems();
        if (!cart.Any())
        {
            ModelState.AddModelError(string.Empty, "Your cart is empty.");
        }

        if (model.UseSavedProfile)
        {
            // When using saved profile, FullName/Address/Phone are populated from account data.
            // Remove field-level validation errors for these inputs before validation check.
            RemoveModelStateKey(nameof(model.FullName));
            RemoveModelStateKey(nameof(model.Address));
            RemoveModelStateKey(nameof(model.PhoneNumber));

            if (string.IsNullOrWhiteSpace(model.EmailAddress))
            {
                ModelState.AddModelError(nameof(model.EmailAddress), "Enter your email to load saved details.");
            }
            else
            {
                User? savedUser = await _userRepository.GetUserByEmailAsync(model.EmailAddress);
                if (savedUser == null)
                {
                    ModelState.AddModelError(nameof(model.EmailAddress), "No saved account found for this email.");
                }
                else
                {
                    model.FullName = savedUser.Username;
                    model.Address = savedUser.Address ?? string.Empty;
                    model.PhoneNumber = savedUser.PhoneNumber ?? string.Empty;
                }
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Generate invoice data from the cart items and checkout details
        List<CartItem> invoiceItems = cart.Select(item => new CartItem
        {
            ProductId = item.ProductId,
            Name = item.Name,
            Price = item.Price,
            ImageUrl = item.ImageUrl,
            Quantity = item.Quantity
        }).ToList();

        // Create a checkout invoice view model to pass to the invoice view
        CheckoutInvoiceViewModel invoice = new()
        {
            FullName = model.FullName,
            Address = model.Address,
            EmailAddress = model.EmailAddress,
            PhoneNumber = model.PhoneNumber,
            PaymentMethod = model.PaymentMethod,
            InvoiceDate = DateTime.UtcNow,
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Items = invoiceItems,
            Total = cart.Sum(item => item.Price * item.Quantity)
        };

        HttpContext.Session.SetObject("LastInvoice", invoice);
        _cartService.ClearCart();

        return View("Invoice", invoice);

    // Helper method to remove model state errors for a specific key and its nested properties (e.g., "FullName" and "FullName.SomeNestedProperty").
        void RemoveModelStateKey(string key)
        {
            var keysToRemove = ModelState.Keys
                .Where(k => k.Equals(key, StringComparison.OrdinalIgnoreCase)
                         || k.EndsWith($".{key}", StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var keyToRemove in keysToRemove)
            {
                ModelState.Remove(keyToRemove);
            }
        }
    }

    // The SendEmail action method retrieves the last generated invoice from the session and attempts to send it via email using the IEmailService.
    // It also handles success and failure scenarios for sending the email.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendEmail()
    {
        CheckoutInvoiceViewModel? invoice = HttpContext.Session.GetObject<CheckoutInvoiceViewModel>("LastInvoice");
        if (invoice == null)
        {
            TempData["CartMessage"] = "Invoice information not found.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _emailService.SendInvoiceEmailAsync(invoice);
            TempData["InvoiceMessage"] = $"Invoice email sent to {invoice.EmailAddress}.";
        }
        catch
        {
            TempData["InvoiceMessage"] = "Invoice email could not be sent. Please check email settings.";
        }

        return View("Invoice", invoice);
    }
}
