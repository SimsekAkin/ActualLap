using System.Diagnostics; 
using Microsoft.AspNetCore.Mvc; 
using MyWebStore.Repositories.ProductRepo; 

namespace MyWebStore.Controllers;

/// <summary>
/// The HomeController handles requests for the homepage, product details, and static pages like privacy.
/// </summary>
public class HomeController : Controller
{
    private readonly IProductRepository _productRepository; // Repository dependency used to fetch products for index/details.

    public HomeController(IProductRepository productRepository)
    {
        _productRepository = productRepository; 
    }


    // Loads products and optionally filters them by the search query 'q'.
    // This is a GET method, so it can be accessed via URL query parameters like /Home/Index?q=searchterm.
    // If there is no search term, it will return all products.
    public async Task<IActionResult> Index(string? q)
    {
        IEnumerable<Product> products = await _productRepository.GetAllProductsAsync(q); // Fetch all (or filtered) products asynchronously.
        ViewData["q"] = q; // Keep the current query so the view can display "Results for ...".
        return View(products); // Pass product list to Views/Home/Index.cshtml.
    }

    // GET: /Home/Details/{id}
    // Loads one product by ID and redirects to Index with a message if no matching record exists.
    // This is a GET method, so it can be accessed via URL like /Home/Details/5 where 5 is the product ID.
    public async Task<IActionResult> Details(int id)
    {
        Product? product = await _productRepository.GetProductByIdAsync(id); // Retrieve one product by primary key.
        if (product == null) // If no matching product exists, do not render details page.
        {
            TempData["HomeMessage"] = "Product not found."; // Store a one-time message for the next request.
            return RedirectToAction(nameof(Index)); // Redirect user back to homepage product list.
        }
        return View(product); // Render Details view with the found product model.
    }

    // Loads the privacy page.
    public IActionResult Privacy()
    {
        return View(); // Returns static privacy page.
    }

    /// <summary>
    /// The Error action method returns an error view model with request ID for troubleshooting.
    /// </summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] // Disable caching for error responses.
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }); // Show trace ID in error view.
    }
}
