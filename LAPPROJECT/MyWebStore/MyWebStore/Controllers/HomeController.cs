using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models;
using MyWebStore.Repositories.ProductRepo;

namespace MyWebStore.Controllers;

public class HomeController : Controller
{
    private readonly IProductRepository _productRepository;

    public HomeController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    
    }

    // The Index action method retrieves products and optionally filters by a search query.
    public async Task<IActionResult> Index(string? q)
    {
        IEnumerable<Product> products = await _productRepository.GetAllProductsAsync(q);
        ViewData["q"] = q;
        return View(products);
    }

    // The Details action method retrieves a specific product by its ID and returns it to the view. If the product is not found, it returns a NotFound result.
    public async Task<IActionResult> Details(int id)
    {
        Product? product = await _productRepository.GetProductByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// The Error action method returns an error view with an ErrorViewModel containing the current request.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
