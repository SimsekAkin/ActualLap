using Microsoft.AspNetCore.Mvc;
using MyWebStore.Extensions; // Session helper extensions for storing/retrieving complex objects.
using MyWebStore.Repositories.UserRepo;
using MyWebStore.Services.CartService; 

namespace MyWebStore.Controllers;

/// <summary>
/// The CartController manages the shopping cart functionality, including adding/removing items, adjusting quantities, and handling the checkout process.
/// It interacts with the ICartService to manage cart operations and IUserRepository to retrieve user information for checkout.
/// The controller also uses session storage to maintain cart state and pass invoice data between actions.
/// </summary>
public class CartController : Controller
{
    private readonly ICartService _cartService; // Service that owns all cart operations (session-backed).
    private readonly IUserRepository _userRepository; // Repository used to load logged-in user profile for checkout prefill.

    public CartController(ICartService cartService, IUserRepository userRepository)
    {
        _cartService = cartService;
        _userRepository = userRepository;
    }

    // GET: /Cart/Index
    // Displays the current cart content.
    public IActionResult Index()
    {
        List<CartItem> cart = _cartService.GetCartItems(); // Read cart items from cart service/session.
        return View(cart); // Render Views/Cart/Index.cshtml with cart list model.
    }

    // POST: /Cart/Add
    // Adds one unit of a product and returns user to the details page of that product.
    [HttpPost]
    public async Task<IActionResult> Add(int id)
    {
        bool added = await _cartService.AddToCartAsync(id); // Try add product by ID.
        if (!added)// if product was not added (e.g. invalid ID), we set a friendly error message and redirect back to the homepage.
        {
            TempData["CartMessage"] = "Product is no longer available."; // Friendly message instead of error page.
            return RedirectToAction("Index", "Home");
        }

        TempData["CartMessage"] = "Product added to cart."; // One-time success message for redirected page.

        return RedirectToAction("Details", "Home", new { id }); // Redirect back to product details.
    }

    // POST: /Cart/Remove
    // Removes an item from the cart completely.
    [HttpPost]
    public IActionResult Remove(int id)
    {
        _cartService.RemoveFromCart(id); // Remove line item by product ID.
        return RedirectToAction(nameof(Index)); // Return to cart overview.
    }

    // POST: /Cart/Increase
    // Increases quantity of the selected cart line by 1.
    [HttpPost]
    public IActionResult Increase(int id)
    {
        _cartService.IncreaseQuantity(id); // Increment product quantity.
        return RedirectToAction(nameof(Index)); // Refresh cart page.
    }

    // POST: /Cart/Decrease
    // Decreases quantity of the selected cart line by 1 (service decides min/removal behavior).
    [HttpPost]
    public IActionResult Decrease(int id)
    {
        _cartService.DecreaseQuantity(id); // Decrement product quantity.
        return RedirectToAction(nameof(Index)); // Refresh cart page.
    }

    // GET: /Cart/Checkout
    // Opens checkout form; redirects back if cart is empty.
    // If user is logged in, prefill checkout form with their profile data.
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        List<CartItem> cart = _cartService.GetCartItems(); // Read current cart.
        if (!cart.Any())
        {
            TempData["CartMessage"] = "Your cart is empty."; // Inform user why checkout was blocked.
            return RedirectToAction(nameof(Index)); // Prevent entering checkout with empty cart.
        }

        CheckoutViewModel model = new();
        int? currentUserId = HttpContext.Session.GetInt32("CurrentUserId");// Check if user is logged in by looking for their ID in session.

        if (currentUserId.HasValue)// If user is logged in, load their profile data to prefill checkout form.
        {
            User? user = await _userRepository.GetUserByIdAsync(currentUserId.Value);// Retrieve user profile from repository using ID from session.
            if (user != null)
            {
                model.FullName = user.Username;// Prefill full name from user profile.
                model.BillingAddress = user.Address;// Prefill billing address from user profile.
                model.EmailAddress = user.Email;// Prefill email address from user profile.
                model.PhoneNumber = user.PhoneNumber ?? string.Empty;// Prefill phone number from user profile if provided.
            }
        }

        return View(model); // Render checkout form (prefilled when user is logged in).
    }

    // POST: /Cart/Checkout
    // Validates checkout form, builds invoice view model, stores invoice in session, and clears cart.
    // If validation fails, redisplay form with error messages.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout(CheckoutViewModel model)
    {
        List<CartItem> cart = _cartService.GetCartItems(); // Read cart again to prevent stale/invalid checkout.
        if (!cart.Any())
        {
            ModelState.AddModelError(string.Empty, "Your cart is empty."); // Global form-level validation error.
        }

        // If user wants different delivery address, require ShippingAddress.
        // Otherwise reuse BillingAddress as ShippingAddress.
        if (model.UseDifferentShippingAddress)//if user checked the option to use a different shipping address
        {
            if (string.IsNullOrWhiteSpace(model.ShippingAddress))// If separate shipping address is requested, ensure it's not empty.
            {
                ModelState.AddModelError(nameof(model.ShippingAddress), "Enter a shipping address or uncheck 'Deliver to another address'.");
            }
        }
        else
        {
            model.ShippingAddress = model.BillingAddress;
        }

        if (!ModelState.IsValid)
        {
            return View(model); // Return same form with validation messages.
        }

        // Create detached invoice item list so invoice snapshot stays stable.
        List<CartItem> invoiceItems = cart.Select(item => new CartItem
        {
            ProductId = item.ProductId,// Copy product ID for reference.
            Name = item.Name,// Copy product name for invoice snapshot.
            Price = item.Price,// Copy unit price for invoice snapshot.
            ImageUrl = item.ImageUrl,// Copy image URL for invoice snapshot.
            Quantity = item.Quantity// Copy quantity for invoice snapshot.
        }).ToList();

        // Build invoice view model from checkout input + cart snapshot.
        CheckoutInvoiceViewModel invoice = new()
        {
            FullName = model.FullName,// Copy full name from checkout form.
            BillingAddress = model.BillingAddress,// Copy billing address from checkout form.
            ShippingAddress = model.ShippingAddress,// Copy shipping address from checkout form.
            EmailAddress = model.EmailAddress,// Copy email address from checkout form.
            PhoneNumber = model.PhoneNumber,// Copy phone number from checkout form.
            PaymentMethod = model.PaymentMethod,// Copy payment method from checkout form.
            InvoiceDate = DateTime.UtcNow,// Set invoice creation date-time.
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}",// Generate unique invoice number.
            Items = invoiceItems,// Assign copied invoice items.
            Total = cart.Sum(item => item.Price * item.Quantity)// Calculate total by summing line totals (price * quantity) for all cart items.
        };

        HttpContext.Session.SetObject("LastInvoice", invoice); // Store invoice in session for later use if needed.
        _cartService.ClearCart(); //empty the cart.

        return View("Invoice", invoice); // Show invoice page directly after successful checkout.
    }
}
