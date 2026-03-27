using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyWebStore.Models;
using MyWebStore.Services.ProductService;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Repositories.TypeRepo;
using MyWebStore.Models.Enums;

namespace MyWebStore.Controllers;

public class ProductAdminController : Controller
{
    private readonly IProductService _productService;
    private readonly IProductRepository _productRepository;
    private readonly ITypeRepository _typeRepository;

    public ProductAdminController(IProductService productService, IProductRepository productRepository, ITypeRepository typeRepository)
    {
        _productService = productService;
        _productRepository = productRepository;
        _typeRepository = typeRepository;
    }

    // The Index action method retrieves all products and their associated types from the database and passes them to the view for display.
    public async Task<IActionResult> Index()
    {
        List<Product> products = (await _productRepository.GetAllProductsAsync()).ToList();
        var types = (await _typeRepository.GetAllTypesAsync()).ToDictionary(t => t.Id, t => t.Name);

        ViewBag.TypeNames = types;
        return View(products);
    }

    // The Create action methods handle the display of the product creation form and the processing of the form submission.
    public async Task<IActionResult> Create()
    {
        await PopulateTypeOptionsAsync();
        ViewData["FormMode"] = "Create";
        return View("Upsert", new Product());
    }

    // The Create POST action method validates the submitted product data, adds the new product to the database if valid, 
    // and redirects back to the product list. If validation fails, it redisplays the form with validation messages.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            await PopulateTypeOptionsAsync();
            ViewData["FormMode"] = "Create";
            return View("Upsert", product);
        }

        await _productRepository.AddProductAsync(product);
        TempData["AdminMessage"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // The Edit action methods handle the display of the product editing form and the processing of the form submission for updating an existing product.
    public async Task<IActionResult> Edit(int id)
    {
        Product? product = await _productRepository.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        await PopulateTypeOptionsAsync();
        ViewData["FormMode"] = "Edit";
        return View("Upsert", product);
    }

    // The Edit POST action method validates the submitted product data, updates the existing product in the database if valid,
    [HttpPost]
    [ValidateAntiForgeryToken]//This attribute ensures that the edit action can only be invoked via a POST request
    public async Task<IActionResult> Edit(Product product)
    {
        if (!ModelState.IsValid)
        {
            await PopulateTypeOptionsAsync();
            ViewData["FormMode"] = "Edit";
            return View("Upsert", product);
        }

        UpdateEnum updateResult = await _productService.UpdateProductAsync(product);
        if(updateResult == UpdateEnum.Updated)
        {
            TempData["AdminMessage"] = "Product updated successfully.";
        }
        else if(updateResult == UpdateEnum.NoChanges)
        {
            TempData["AdminMessage"] = "No changes detected. Product was not updated.";
        }
        else if(updateResult == UpdateEnum.NotFound)
        {
            TempData["AdminMessage"] = "Product not found. Update failed.";
        }
        return RedirectToAction(nameof(Index));
    }

    // The Delete action method handles the deletion of a product by its ID and redirects back to the product list after successful deletion.
    [HttpPost]
    [ValidateAntiForgeryToken]//This attribute ensures that the delete action can only be invoked via a POST request
    public async Task<IActionResult> Delete(int id)
    {
        await _productRepository.DeleteProductByIdAsync(id);
        TempData["AdminMessage"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // This private method populates the ViewBag with a list of product types to be used in dropdowns in the Create and Edit views.
    private async Task PopulateTypeOptionsAsync()
    {
        var types = await _typeRepository.GetAllTypesAsync();
        ViewBag.TypeOptions = types.Select(t => new SelectListItem
        {
            Value = t.Id.ToString(),
            Text = t.Name
        }).ToList();
    }
}
