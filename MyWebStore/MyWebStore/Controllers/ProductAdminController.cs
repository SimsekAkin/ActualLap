using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyWebStore.Models;
using MyWebStore.Services.ProductService;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Repositories.TypeRepo;
using MyWebStore.Models.Enums;

namespace MyWebStore.Controllers;

/// <summary>
/// Handles admin-only CRUD operations for products.
/// Create and Edit actions share the same Upsert.cshtml view;
/// the active mode is communicated via <c>ViewData["FormMode"]</c>.
/// </summary>
public class ProductAdminController : Controller
{
    private readonly IProductService _productService;       // Used for UpdateProductAsync — field comparison logic lives here.
    private readonly IProductRepository _productRepository; // Add / GetById / GetAll / Delete go directly through the repo.
    private readonly ITypeRepository _typeRepository;       // Fetches all categories for the dropdown.

    /// <summary>
    /// Receives required dependencies via constructor injection.
    /// </summary>
    public ProductAdminController(IProductService productService, IProductRepository productRepository, ITypeRepository typeRepository)
    {
        _productService = productService;
        _productRepository = productRepository;
        _typeRepository = typeRepository;
    }

    /// <summary>
    /// Lists all products; passes category names to the view via ViewBag.
    /// </summary>
    public async Task<IActionResult> Index()
    {
        List<Product> products = (await _productRepository.GetAllProductsAsync()).ToList(); // Fetch all products from the database.
        var types = (await _typeRepository.GetAllTypesAsync()).ToDictionary(t => t.Id, t => t.Name); // Build an Id → Name lookup dictionary.

        ViewBag.TypeNames = types; // Used in the view to convert TypeId to a human-readable category name.
        return View(products);
    }

    /// <summary>
    /// Opens the new product form (GET).
    /// Renders Upsert.cshtml in "Create" mode with an empty <see cref="Product"/>.
    /// </summary>
    public async Task<IActionResult> Create()
    {
        await PopulateTypeOptionsAsync();     // Load the category list into ViewBag for the dropdown.
        ViewData["FormMode"] = "Create";      // Upsert.cshtml reads this to decide the page title and button text.
        return View("Upsert", new Product()); // Open the form with an empty model.
    }

    /// <summary>
    /// Processes the new product form (POST).
    /// Redisplays the form if ModelState is invalid; otherwise persists the product to the database.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken] // Validates the anti-forgery token to protect against CSRF attacks.
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid) // Re-show the form if any data annotation rule was violated.
        {
            await PopulateTypeOptionsAsync(); // Repopulate the dropdown so it is not lost on redisplay.
            ViewData["FormMode"] = "Create";
            return View("Upsert", product); // Preserve the user's input while redisplaying the form.
        }

        await _productRepository.AddProductAsync(product); // Persist the valid product to the database.
        TempData["AdminMessage"] = "Product created successfully."; // Success message displayed on the Index page.
        return RedirectToAction(nameof(Index)); // Redirect to the product list.
    }

    /// <summary>
    /// Opens the edit form for an existing product (GET).
    /// Returns 404 if the product is not found.
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        Product? product = await _productRepository.GetProductByIdAsync(id); // Look up the product in the database.
        if (product == null)
        {
            TempData["AdminMessage"] = "Product not found."; // Show a user-friendly message instead of returning a raw 404 page.
            return RedirectToAction(nameof(Index)); // Send the user back to the product list.
        }

        await PopulateTypeOptionsAsync(); // Populate the category dropdown.
        ViewData["FormMode"] = "Edit";    // Upsert.cshtml will show the "Update" button and "Edit Product" title.
        return View("Upsert", product);   // Open the form pre-filled with the existing product data.
    }

    /// <summary>
    /// Processes the product update form (POST).
    /// Sets a different TempData message depending on the <see cref="UpdateEnum"/> result.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken] // CSRF protection — requests without a valid token are rejected.
    public async Task<IActionResult> Edit(Product product)
    {
        if (!ModelState.IsValid) // Re-show the form if validation failed.
        {
            await PopulateTypeOptionsAsync();// display again the dropdown with categories if validation fails and we need to redisplay the form
            ViewData["FormMode"] = "Edit";
            return View("Upsert", product);
        }

        UpdateEnum updateResult = await _productService.UpdateProductAsync(product); // Compare fields and write to the database only if something changed.
        if (updateResult == UpdateEnum.Updated)
        {
            TempData["AdminMessage"] = "Product updated successfully."; // At least one field changed — record was saved.
        }
        else if (updateResult == UpdateEnum.NoChanges)
        {
            TempData["AdminMessage"] = "No changes detected. Product was not updated."; // No fields changed — database write was skipped.
        }
        else if (updateResult == UpdateEnum.NotFound)
        {
            TempData["AdminMessage"] = "Product not found. Update failed."; // Product was deleted between load and submit.
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Deletes the specified product and redirects to the product list (POST).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken] 
    public async Task<IActionResult> Delete(int id)
    {
        await _productRepository.DeleteProductByIdAsync(id); // Remove the product from the database.
        TempData["AdminMessage"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Populates the category dropdown used by the Create and Edit forms.
    /// The result is stored in <c>ViewBag.TypeOptions</c> as a list of <see cref="SelectListItem"/>.
    /// </summary>
    private async Task PopulateTypeOptionsAsync()
    {
        var types = await _typeRepository.GetAllTypesAsync(); // Fetch all categories.
        ViewBag.TypeOptions = types.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(), // <option value="1"> — sent as TypeId on form submit.
            Text = t.Name            // <option>Electronics</option> — text visible to the user.
        }).ToList();
    }
}
