LAP EXAMPLE PROJECT



\*\*ZEITSCHÄTZUNG\*\*

\---

Zeitschaetzung (max. 6 Stunden, von Grund auf)

\*\*PLANEN \& VORBEREITUNG\*\*

Aufgabenanalyse und Planung: 30 Minuten

ER-Diagramm und Datenmodell: 30 Minuten

Projekt-Setup (VS Code, .NET, MVC, Pakete): 40 Minuten

\*\*IMPLEMENTIERUNG\*\*

Datenbank, Migration, Seed-Daten: 1 Stunde

Hauptfunktionen implementieren (CRUD, Warenkorb, Checkout, ??Login/Register??): 2 Stunden 20 Minuten

Funktionstest (manuell) und Fehlerbehebung: 30 Minuten

Dokumentation und kurze Vorbereitung fuer Erklaerung: 30 Minuten

Pufferzeit fuer unerwartete Probleme: 30 Minuten

*-----------------------------------*
FIRST THINGS FIRST 
1- VSCode kurulu mu? Start menüsünde “Visual Studio Code” ara. degilse: Visual Studio Code kur. https://code.visualstudio.com/
2-.VS Code terminalini aç ,dotnet --version yoksa kur: NET 10 SDK kur.                          https://dotnet.microsoft.com/en-us/download 
3-Terminali kapat ac , tekrar kontrol et. Terminal açıp doğrula:
    dotnet --version
    dotnet --info
4-USB’den projeyi örnegin desktopa kopyala.Desktop’taki proje klasörünü VS Code ile aç.
5-Proje klasöründe çalıştır:Terminalde proje dosyasının olduğu klasöre gir:
    cd .\MyWebStore\MyWebStore
    dotnet restore
    dotnet build
    dotnet run
*-----------------------------------*


VSCODE

1-CREATE PROJECT

view ->terminal
git --version , dotnet --version , dotnet --list-sdks  (in csproj  targetframework)

in vscode terminal -> dotnet --version             ...is dotnet installed? if version number appears: .net10.0 ,that shows, that it is installed

 					if it is not installed then clickthis link and install dotnet: https://dotnet.microsoft.com/en-us/download .net10.0

go to right directory that you wanted to create the project

 	mkdir MyWebStore

 	cd MyWebStore

 	dotnet new mvc -n MyWebStore

open the new folder in vscode , you can see a brand new mvc project template

 	cd .\\MyWebStore\\   (C:\\Users\\SimsekAkin\\Desktop\\LAPPROJECT\\MyWebStore\\MyWebStore>)

 	dotnet run      ---you will see sth like :" now listening on: http:// localhaost:5245 " tab to this link

 

2-SQLITE SETTINGS
\*dotnet add package Microsoft.EntityFrameworkCore.Tools

 	\*dotnet add package Microsoft.EntityFrameworkCore.Sqlite --this make it possible to SQL db-connection with Entity Framework Core ORM. attention to version!

 	\*dotnet add package Microsoft.EntityFrameworkCore.Design     --this make it possible to migrations and db schema

\*dotnet add .\\MyWebStore\\MyWebStore.csproj package BCrypt.Net-Next  TERMINALDE



you should create a product ,type , user, order, orderdetail class : nullable icin \[Required] yaz. bunun icin e using System.ComponentModel.DataAnnotations;ekle, namespace mutlaka ekle.null exceptiondan kacinmak icin eger mutlaka en az 1 iliski olacaksa nav. propertyler icersinde = new () diyerek null olmayacagini belirt. Models-> Entities
PRODUCT: using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;



namespace MyWebStore.Models.Entities;

/// <summary>

/// The Product class represents a product in the web store.

/// It contains properties for the product's name, price, description, image URL, and type. It also has navigation properties for the order details and the type of the product.

/// </summary>

public class Product

{

    public int Id { get; set; }

    \[Required]

    public string Name { get; set; }= string.Empty;

    \[Required]

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    \[Required]

    public int TypeId { get; set; }



    // Navigation property for products

    \[ValidateNever]

    public ICollection<OrderDetail> OrderDetails { get; set; }= new List<OrderDetail>();//if there is only orders table , then make this collection <order> instead of <orderdetail>

    \[ValidateNever]

    public Type Type { get; set; } = null!;

}
public class Type

{

    public int Id { get; set; }

    \[Required]

    public string Name { get; set; } = string.Empty;



    // Navigation property for products

    public ICollection<Product> Products { get; set; } = new List<Product>();

}
public class User

{

    public int Id { get; set; }

    \[Required]

    public string Username { get; set; }= string.Empty;

    \[Required]

    public string PasswordHash { get; set; }= string.Empty;

    \[Required]

    public bool IsAdmin { get; set; }// if there is no login , we can remove this property.

    \[Required]

    \[EmailAddress]

    public string Email { get; set; }= string.Empty;

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }



    // Navigation property for orders

    //if a user can create account without placing an order, then we need to make this collection nullable

    //if a user must place an order to create an account, then we can make this collection non-nullable, initialize it to an empty list, and remove the nullability

    public ICollection<Order>? Orders { get; set; }

}
------------
using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;
public class Order
{
    public int Id { get; set; }
    [Required]
    public DateTime OrderDate { get; set; }
    [Required]
    public int UserId { get; set; }
    [Required]
    public decimal Total { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
public class OrderDetail
{
    public int Id { get; set; }
    [Required]
    public int OrderId { get; set; }
    [Required]
    public int ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }

    // Navigation properties
    public Order Order { get; set; }= null!;
    public Product Product { get; set; }= null!;
}
using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.Entities;

/// <summary>
/// The User class represents a user in the web store. 
/// It contains properties for the user's username, password hash, admin status, email, and address information. It also has a navigation property for the orders associated with the user.
/// </summary>
public class User
{
    public int Id { get; set; }
    [Required]
    public string Username { get; set; }= string.Empty;
    [Required]
    public string PasswordHash { get; set; }= string.Empty;
    [Required]
    public bool IsAdmin { get; set; }// if there is no login , we can remove this property.
    [Required]
    [EmailAddress]
    public string Email { get; set; }= string.Empty;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }

    // Navigation property for orders
    //if a user can create account without placing an order, then we need to make this collection nullable
    //if a user must place an order to create an account, then we can make this collection non-nullable, initialize it to an empty list, and remove the nullability
    public ICollection<Order>? Orders { get; set; }
}
public class Type   
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;

    // Navigation property for products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyWebStore.Models.Entities;
/// <summary>
/// The Product class represents a product in the web store. 
/// It contains properties for the product's name, price, description, image URL, and type. It also has navigation properties for the order details and the type of the product.
/// </summary>
public class Product
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }= string.Empty;
    [Required]
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    [Required]
    public int TypeId { get; set; }

    // Navigation property for products 
    [ValidateNever]// this prevents the validation of the OrderDetails collection when validating the Product model. This is useful because we don't want to validate the related entities when validating the main entity.
    public ICollection<OrderDetail> OrderDetails { get; set; }= new List<OrderDetail>();//if there is only orders table , then make this collection <order> instead of <orderdetail>
    [ValidateNever]
    public Type Type { get; set; } = null!;
}

under Models folder create a Appdbcontext class:

using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Models;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<MyWebStore.Models.Entities.Type> Types { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; } 
        
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=app.db");
    }
}

\*program.cs icerisine builder.buildden once ,bunu ekle:
builder.Services.AddDbContext<AppDbContext>(options =>

    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));//SQLite configuration



\*program.cs icerisine builder.Build den sonra : // Apply migrations and seed the database

using (var scope = app.Services.CreateScope())

{

    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    context.Database.Migrate();// Apply any pending migrations

    SeedData.Initialize(context);// Seed the database with initial data

}

\* in appsettings.json: "Logging": {

    "LogLevel": {

      "Default": "Information",

      "Microsoft.AspNetCore": "Warning"

    }

  },

  "AllowedHosts": "\*",

  "ConnectionStrings": {

    "DefaultConnection": "Data Source= app.db"

  }    add connectionstrings



3- DB MIGRATION PROCESS

   IN terminal:   dotnet ef migrations add InitialCreate  (eger ef tool sürümü eski ise : **dotnet tool update -g dotnet-ef  ile güncelle)**

 		  dotnet ef database update



extentions: kismindan SQLite (alexcvzz) indir .For SQLite file to read properly. view altinda\_commandpalette ac. oradan Explorer: Focus on SQLite Exporer View sec
SQLite: Open Database in Explorer   secenegini sec veya yaz . sol altta bir databse explorer acilacak.oradan sql sorgular yazabilirsin. sorguyu secip sag tus ile run query secip sorguyu calistirabilirsin.



###### SeedData.cs isimli models altinda bir sinif olustur . ardindan bu Seed datayi sinavda verilen bilgilerle doldur.

namespace MyWebStore.Models;

/// <summary>
/// The SeedData class is responsible for seeding the database with initial data.
/// It checks if there are any existing types, products, users, orders, or order details in the database, and if not, it adds a predefined set of data.
/// This ensures that the application has some data to work with when it is first run. The Initialize method is called during application startup to perform the seeding operation.
/// </summary>
public static class SeedData
{
    // This method seeds the database with initial data 
    public static void Initialize(AppDbContext context)
    {
        var random = new Random();

        // Check if there are any types in the database. If not, add some default types.
        if(!context.Types.Any())
        {
            context.Types.AddRange(
                new MyWebStore.Models.Entities.Type { Name = "Rose" },
                new MyWebStore.Models.Entities.Type { Name = "Tulip" },
                new MyWebStore.Models.Entities.Type { Name = "Orchid" },
                new MyWebStore.Models.Entities.Type { Name = "Lily" },
                new MyWebStore.Models.Entities.Type { Name = "Daisy" }
            );

            context.SaveChanges();
        }

        // Check if there are any products in the database. If not, add some default products.
        if (!context.Products.Any())
        {
            context.Products.AddRange(
                new Product { Name = "Red Rose", Price = 9.99m, TypeId = 1 },
                new Product { Name = "Yellow Tulip", Price = 7.99m, TypeId = 2 },
                new Product { Name = "Purple Orchid", Price = 14.99m, TypeId = 3 },
                new Product { Name = "Pink Lily", Price = 12.99m, TypeId = 4 },
                new Product { Name = "White Daisy", Price = 6.99m, TypeId = 5 }
            );
        }


        // Check if default users exist in the database. If not, add missing users.
        var defaultUsers = new List<User>
        {
            new User { Username= "Admin", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Admin123"), IsAdmin = true, Email = "admin@example.com", Address="0 main street,wien,Austria" },
            new User { Username = "John Doe", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password123"), IsAdmin=false, Email = "john.doe@example.com", Address="1 main street,wien,Austria"},
            new User { Username = "Jane Smith", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password456"), IsAdmin=false, Email = "jane.smith@example.com", Address="2 main street,wien,Austria"},
            new User { Username = "Jane Doe", PasswordHash =  BCrypt.Net.BCrypt.HashPassword("Password789"), IsAdmin=false, Email = "jane.doe@example.com", Address="3 main street,wien,Austria"}
        };

        foreach (var user in defaultUsers)
        {
            if (!context.Users.Any(u => u.Email == user.Email))
            {
                context.Users.Add(user);
            }
        }

        context.SaveChanges();


        // Check if there are any orders in the database. If not, add some default orders 
        if(!context.Orders.Any())
        {
            var orders=new List<Order>();
            var defaultUserEmails = defaultUsers.Select(u => u.Email).ToList();
            var userIds = context.Users
                .Where(u => defaultUserEmails.Contains(u.Email))
                .Select(u => u.Id)
                .ToList();

            if (userIds.Count == 0)
            {
                context.SaveChanges();
                return;
            }

            for (int i = 1; i <= 20; i++)
            {
                orders.Add(new Order
                {
                    OrderDate = DateTime.Now.AddDays(-random.Next(1, 31)), // Adds random order date within the last 30 days
                    Total = 0,                          // Total will be calculated later based on the order details
                    UserId = userIds[random.Next(userIds.Count)]
                });
            }
            context.Orders.AddRange(orders);    
            context.SaveChanges(); // Save changes to generate order IDs for the order details    

            // Check if there are any order details in the database. If not, add some default order details for each order.
            var orderDetails=new List<OrderDetail>();
            var defaultProductNames = new[]
            {
                "Red Rose",
                "Yellow Tulip",
                "Purple Orchid",
                "Pink Lily",
                "White Daisy"
            };

            var products = context.Products
                .Where(p => defaultProductNames.Contains(p.Name))
                .Select(p => new { p.Id, p.Price })
                .ToList();

            if (products.Count == 0)
            {
                context.SaveChanges();
                return;
            }

            foreach (var order in context.Orders) // Iterate through each order in the database to create order details for each order(context.Orders=queryable) 
            {
                int numberOfProducts = random.Next(1, 4); // Each order will have between 1 and 3 order details
                decimal orderTotal = 0; // Initialize order total, to calculate the total amount for the order

                for (int i = 0; i < numberOfProducts; i++)
                {   
                    var product = products[random.Next(products.Count)];
                    int productId = product.Id;
                    decimal unitPrice = product.Price;
                    int quantity = random.Next(1, 4);

                    orderDetails.Add(new OrderDetail
                    {
                        OrderId = order.Id,                  // Associates the order detail with the current order
                        ProductId = productId,               // Adds random product id between 1 and 5
                        Quantity = quantity,                 // Adds random quantity between 1 and 3
                    });

                    orderTotal += unitPrice * quantity; // Update the order total
                }
                order.Total = orderTotal; // Set the total amount for the order
            }
            context.OrderDetails.AddRange(orderDetails);
        }
        context.SaveChanges();
    }
}

if you execute "dotnet run", then all seed datas will be saved in the database.


4- REPOSITORIES
For all database data processes use repositories.
an example file: \*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*

IPRODUCTREPOSITORY.
using MyWebStore.Models;

namespace MyWebStore.Repositories.ProductRepo;
/// <summary>
/// The IProductRepository interface defines the contract for a product repository in the web store. 
/// It declares methods for retrieving, adding, updating, and deleting products from the database.
/// </summary>
public interface IProductRepository
{
        Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null);
        Task<Product?> GetProductByIdAsync (int id);
        Task<IEnumerable<Product>> GetProductsByTypeIdAsync(int typeId);
        Task AddProductAsync(Product product);
        Task DeleteProductByIdAsync(int id);
}

-------PRODUCT REPOSITORY
using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.ProductRepo;

/// <summary>
/// The ProductRepository class is responsible for handling data operations related to products in the web store. 
/// It implements the IProductRepository interface and uses the AppDbContext to interact with the database.
/// </summary>
public class ProductRepository:IProductRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductRepository> _logger;

      public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
      {
        _context = context;
        _logger = logger;
      }


    // Retrieves all products from the database asynchronously.
    // The method supports an optional search query to filter products by name or type.
      public async Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null)
      {
          try
          { 
            if(!string.IsNullOrWhiteSpace(searchQuery)) // if search funktion is not needed, this if clause can be removed.
            {
                 string query = searchQuery.Trim();
                string pattern = $"%{query}%";
                return await _context.Products
                    .Include(p => p.Type)
                    .AsNoTracking()
                    .Where(p =>
                        EF.Functions.Like(p.Name, pattern) ||
                        (p.Type != null && EF.Functions.Like(p.Type.Name, pattern)))
                    .ToListAsync();
            }
            else
            {
                return await _context.Products
                    .Include(p => p.Type)
                    .AsNoTracking()
                    .ToListAsync();
            }
        
          }
          catch (Exception ex)
          {
            _logger.LogError(ex, "An error occurred while retrieving products.");
            throw;
          }
      }

    // Retrieves a product by its ID from the database asynchronously.
    public async Task<Product?> GetProductByIdAsync(int id)
    {
        try
        {
            return await _context.Products
                            .Include(p => p.Type)
              .AsNoTracking()
              .FirstOrDefaultAsync(p => p.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving product with ID {ProductId}.", id);
            throw;
        }
    }

    // Retrieves products by their type ID from the database asynchronously.
    public async Task<IEnumerable<Product>> GetProductsByTypeIdAsync(int typeId)
    {
        try
        {
            return await _context.Products
              .AsNoTracking()
              .Where(p => p.TypeId == typeId)
              .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving products with Type ID {TypeId}.", typeId);
            throw;
        }
    }

    // Adds a new product to the database asynchronously.
    public async Task AddProductAsync(Product product)
    {
        try
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new product.");
            throw;
        }
    }   

    // Deletes a product from the database asynchronously.
    public async Task DeleteProductByIdAsync(int id)
    {
        try
        {
            await _context.Products.Where(p => p.Id == id).ExecuteDeleteAsync();
            //SaveChangesAsync() is not needed because ExecuteDeleteAsync() directly deletes the record from the database 
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting product with ID {ProductId}.", id);
            throw;
        }
    }
}
\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*

AFTER WRITING REPOS ADD THEM TO program.cs:
using MyWebStore.Repositories.ProductRepo;

using MyWebStore.Repositories.TypeRepo;

using MyWebStore.Repositories.UserRepo;



before builder.build;

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<ITypeRepository, TypeRepository>();

builder.Services.AddScoped<IUserRepository, UserRepository>();



\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*\*
for global error handling :in program.cs:if (!app.Environment.IsDevelopment())

{

    app.UseHsts();// Use HTTP Strict Transport Security in production environment

}



app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

\---

in Home Controller:   \[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]

    public IActionResult Error()

    {

        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    }

\---

Global Exception Handler Middleware in Middleware Folder:
namespace MyWebStore.Middleware;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // This method is called for each HTTP request and is responsible for catching any unhandled exceptions that occur during the processing of the request.
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);

            if (context.Response.HasStarted)// If the response has already started, we can't modify it, so we just rethrow the exception.
            {
                throw;
            }

            if (context.Request.Path.StartsWithSegments("/Home/Error"))// If the error occurs while trying to display the error page, we avoid an infinite loop by returning a simple error message.
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("An unexpected error occurred.");
                return;
            }
            context.Response.Clear();
            context.Response.Redirect("/Home/Error");
        }
    }
}

5- VIEWS AND CONTROLLERS
HOMECONTROLLER
Homecontroller icinde productrepository ekle, constructora da ekle.
ardindan :    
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
------------to show all products in  homepage...and detail action to detail page..------------

VIEW index
@model IEnumerable<MyWebStore.Models.Product>



@{

    ViewData\["Title"] = "Home Page";

}


<div class="container py-4">

     <div class="d-flex flex-column flex-md-row align-items-md-center justify-content-between gap-2 mb-2">
        <h1 class="mb-0">Products</h1>

        <form method="get" asp-controller="Home" asp-action="Index" class="d-flex align-items-center gap-2 ms-md-auto">
            <input type="text"
                   name="q"
                   class="form-control form-control-sm"
                   style="max-width: 220px;"
                   placeholder="Search products..." />
            <button type="submit" class="btn btn-sm btn-outline-secondary" title="Search" aria-label="Search">
                🔍
            </button>
        </form>
    </div>

    @if (!string.IsNullOrWhiteSpace(ViewData["q"]?.ToString()))
    {
        <span class="d-inline-block mb-3 text-muted">Results for "@ViewData["q"]"</span>
    }


    @if (Model != null \&\& Model.Any())

    {

        <div class="row g-4">

            @foreach (Product product in Model)

            {

               var fallbackImage = Url.Content("~/images/defaultimage.jpg");
                var imageUrl = product.ImageUrl;

                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    imageUrl = fallbackImage;
                }
                else if (!imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                         && !imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                         && !imageUrl.StartsWith("/"))
                {
                    imageUrl = Url.Content($"~/images/{imageUrl}");
                }

                <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                    <div class="card h-100">
                        <a asp-controller="Home" asp-action="Details" asp-route-id="@product.Id" class="text-decoration-none">
                            <img src="@imageUrl" alt="@product.Name" class="card-img-top product-card-image" onerror="this.onerror=null; this.src='@fallbackImage';" />
                        </a>

                        <div class="card-body">
                            <h5 class="card-title mb-0">
                                <a asp-controller="Home" asp-action="Details" asp-route-id="@product.Id" class="text-decoration-none text-dark">
                                    @product.Name
                                </a>
                            </h5>
                        </div>
                    </div>
                </div>

            }

        </div>

    }

    else

    {

        <div class="alert alert-info mb-0" role="alert">

            No products found.

        </div>

    }

</div>
VIEW DETAIL
@model MyWebStore.Models.Entities.Product

@{
    ViewData["Title"] = "Product Details";

    var fallbackImage = Url.Content("~/images/defaultimage.jpg");
    var imageUrl = Model.ImageUrl;

    if (string.IsNullOrWhiteSpace(imageUrl))
    {
        imageUrl = fallbackImage;
    }
    else if (!imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
             && !imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
             && !imageUrl.StartsWith("/"))
    {
        imageUrl = Url.Content($"~/images/{imageUrl}");
    }
}

<div class="container py-4">
    <a asp-controller="Home" asp-action="Index" class="btn btn-outline-secondary mb-3">&larr; Back to products</a>

    @if (TempData["CartMessage"] != null)
    {
        <div id="cartMessage" class="alert alert-success" role="alert">
            @TempData["CartMessage"]
        </div>
    }

    <div class="row g-4">
        <div class="col-12 col-md-6">
            <img src="@imageUrl" alt="@Model.Name" class="img-fluid rounded border" onerror="this.onerror=null; this.src='@fallbackImage';" />
        </div>

        <div class="col-12 col-md-6">
            <div class="d-flex justify-content-end mb-2">
                <form asp-controller="Cart" asp-action="Add" method="post">
                    <input type="hidden" name="id" value="@Model.Id" />
                    <button type="submit" class="btn btn-outline-primary" title="Add to cart">
                        🛒
                    </button>
                </form>
            </div>

            <h1 class="mb-3">@Model.Name</h1>
            <p class="mb-2 text-muted">Category: @(Model.Type?.Name ?? "-" )</p>
            <h4 class="text-primary mb-3">@Model.Price.ToString("C")</h4>

            <p class="mb-0">
                @(string.IsNullOrWhiteSpace(Model.Description)
                    ? "No description available for this product."
                    : Model.Description)
            </p>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const message = document.getElementById("cartMessage");
            if (!message) {
                return;
            }

            setTimeout(function () {
                message.classList.add("fade");
                message.classList.add("show");
                message.style.transition = "opacity 0.4s ease";
                message.style.opacity = "0";

                setTimeout(function () {
                    message.remove();
                }, 450);
            }, 2200);
        });
    </script>
}



6-CART- SESSION
in Program.cs, after builder.Services.AddControllersWithViews();  :
builder.Services.AddDistributedMemoryCache();// Add a distributed memory cache for session management

builder.Services.AddSession(options=>        // Configure session options

{

    options.IdleTimeout = TimeSpan.FromMinutes(30);// Set the session timeout to 30 minutes

    options.Cookie.HttpOnly = true;                // Make the session cookie HTTP-only for security

    options.Cookie.IsEssential = true;             // Make the session cookie essential for the application to function properly

});

add  session: app.UseRouting();

app.UseSession();

app.UseAuthorization();

\---

create an Extentions folder for helper methods for adding cart to session:
using System.Text.Json;

namespace MyWebStore.Extensions;

public static class SessionExtensions
{
    // These extension methods allow you to store and retrieve complex objects in the session by serializing them to JSON strings.
    public static void SetObject<T>(this ISession session, string key, T value)
    {
        string jsonValue = JsonSerializer.Serialize(value);
        session.SetString(key, jsonValue);
    }

    // The GetObject method retrieves a JSON string from the session using the specified key and
    // deserializes it back into an object of type T. If the key does not exist or the value is null or whitespace,
    //  it returns the default value for type T.
    public static T? GetObject<T>(this ISession session, string key)
    {
        string? jsonValue = session.GetString(key);
        if (string.IsNullOrWhiteSpace(jsonValue))
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(jsonValue);
    }
}
------

create under Models -> ViewModel folder a cartItem class:
namespace MyWebStore.Models.ViewModel;
public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; }
}
-------
create Cart Controller: CARTCONTROLLER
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


## \--Cart views:

CART VIEW

@model List<MyWebStore.Models.ViewModel.CartItem>

@{
    ViewData["Title"] = "Cart";
}

<div class="container py-4">
    <h1 class="mb-4">Shopping Cart</h1>

    @if (TempData["CartMessage"] != null)
    {
        <div class="alert alert-info" role="alert" data-auto-dismiss="true">
            @TempData["CartMessage"]
        </div>
    }

    @if (Model.Any())
    {
        <div class="table-responsive">
            <table class="table align-middle">
                <thead>
                    <tr>
                        <th>Image</th>
                        <th>Product</th>
                        <th>Quantity</th>
                        <th>Price</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var item in Model)
                    {
                        var fallbackImage = Url.Content("~/images/defaultimage.jpg");
                        var imageUrl = item.ImageUrl;

                        if (string.IsNullOrWhiteSpace(imageUrl))
                        {
                            imageUrl = fallbackImage;
                        }
                        else if (!imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                                 && !imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                                 && !imageUrl.StartsWith("/"))
                        {
                            imageUrl = Url.Content($"~/images/{imageUrl}");
                        }

                        <tr>
                            <td class="cart-image-cell">
                                <img src="@imageUrl" alt="@item.Name" class="img-fluid rounded cart-item-image" onerror="this.onerror=null; this.src='@fallbackImage';" />
                            </td>
                            <td>@item.Name</td>
                            <td>
                                <div class="d-inline-flex align-items-center gap-2">
                                    <form asp-controller="Cart" asp-action="Decrease" method="post" class="d-inline">
                                        <input type="hidden" name="id" value="@item.ProductId" />
                                        <button type="submit" class="btn btn-sm btn-outline-secondary">-</button>
                                    </form>

                                    <span>@item.Quantity</span>

                                    <form asp-controller="Cart" asp-action="Increase" method="post" class="d-inline">
                                        <input type="hidden" name="id" value="@item.ProductId" />
                                        <button type="submit" class="btn btn-sm btn-outline-secondary">+</button>
                                    </form>
                                </div>
                            </td>
                            <td>@((item.Price * item.Quantity).ToString("C"))</td>
                            <td class="text-end">
                                <form asp-controller="Cart" asp-action="Remove" method="post" class="d-inline">
                                    <input type="hidden" name="id" value="@item.ProductId" />
                                    <button type="submit" class="btn btn-sm btn-outline-danger">Remove</button>
                                </form>
                            </td>
                        </tr>
                    }
                </tbody>
                <tfoot>
                    <tr>
                        <th colspan="3" class="text-end">Total</th>
                        <th>@Model.Sum(x => x.Price * x.Quantity).ToString("C")</th>
                        <th></th>
                    </tr>
                </tfoot>
            </table>
        </div>

        <div class="d-flex justify-content-end">
            <a asp-action="Checkout" class="btn btn-primary">Proceed to checkout</a>
        </div>
    }
    else
    {
        <div class="alert alert-info" role="alert">
            Your cart is empty.
        </div>
    }
</div>




\---

Checkout View
@model MyWebStore.Models.ViewModel.CheckoutViewModel

@{
    ViewData["Title"] = "Checkout";
}

<div class="container py-4">
    <h1 class="mb-4">Checkout</h1>

    <form asp-action="Checkout" method="post" class="row g-3">
        @Html.AntiForgeryToken()
        <div asp-validation-summary="ModelOnly" class="text-danger"></div>

        <div class="col-12">
            <div class="form-check form-switch fs-5">
                <input asp-for="UseSavedProfile" class="form-check-input" />
                <label asp-for="UseSavedProfile" class="form-check-label">Use my saved account details</label>
            </div>
        </div>

        <div id="savedProfileInfoBlock" class="col-12 @(Model.UseSavedProfile ? string.Empty : "d-none")">
            <div class="alert alert-info mb-0" role="alert">
                Enter your email address. Saved profile details will be used automatically.
            </div>
        </div>

        <div id="manualFieldsBlock" class="@(Model.UseSavedProfile ? "d-none" : string.Empty)">
            <div class="col-12">
                <label asp-for="FullName" class="form-label">Full Name</label>
                <input asp-for="FullName" class="form-control" />
                <span asp-validation-for="FullName" class="text-danger"></span>
            </div>

            <div class="col-12">
                <label asp-for="Address" class="form-label">Address</label>
                <textarea asp-for="Address" class="form-control" rows="3"></textarea>
                <span asp-validation-for="Address" class="text-danger"></span>
            </div>

            <div class="col-12 col-md-6">
                <label asp-for="PhoneNumber" class="form-label">Phone Number</label>
                <input asp-for="PhoneNumber" class="form-control" />
                <span asp-validation-for="PhoneNumber" class="text-danger"></span>
            </div>
        </div>

        <div class="col-12">
            <label asp-for="EmailAddress" class="form-label">Email Address</label>
            <input asp-for="EmailAddress" class="form-control" />
            <span asp-validation-for="EmailAddress" class="text-danger"></span>
        </div>

        <div class="col-12">
            <label asp-for="PaymentMethod" class="form-label">Payment Method</label>
            <div class="form-check">
                <input class="form-check-input" type="radio" asp-for="PaymentMethod" value="Invoice" id="payment-invoice" />
                <label class="form-check-label" for="payment-invoice">Invoice</label>
            </div>
            <div class="form-check">
                <input class="form-check-input" type="radio" asp-for="PaymentMethod" value="Credit Card" id="payment-creditcard" />
                <label class="form-check-label" for="payment-creditcard">Credit Card</label>
            </div>
            <span asp-validation-for="PaymentMethod" class="text-danger"></span>
        </div>

        <div class="col-12 d-flex gap-2">
            <button type="submit" class="btn btn-primary">Pay</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Back to cart</a>
        </div>
    </form>
</div>


@section Scripts {
    <partial name="_ValidationScriptsPartial" />
    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const useSavedProfile = document.getElementById("UseSavedProfile");
            const manualFieldsBlock = document.getElementById("manualFieldsBlock");
            const savedProfileInfoBlock = document.getElementById("savedProfileInfoBlock");

            if (!useSavedProfile || !manualFieldsBlock || !savedProfileInfoBlock) {
                return;
            }
            @* Toggles visibility of manual input fields and saved profile info based on the checkbox state. *@
            function toggleCheckoutMode() {
                const isSavedMode = useSavedProfile.checked;
                manualFieldsBlock.classList.toggle("d-none", isSavedMode);
                savedProfileInfoBlock.classList.toggle("d-none", !isSavedMode);

                const manualInputs = manualFieldsBlock.querySelectorAll("input, textarea, select");
                manualInputs.forEach(function (input) {
                    input.disabled = isSavedMode;
                });
            }

            useSavedProfile.addEventListener("change", toggleCheckoutMode);
            toggleCheckoutMode();
        });
    </script>
}

---------------

Invoice  View  -Rechnung

@model MyWebStore.Models.ViewModel.CheckoutInvoiceViewModel

@{
    ViewData["Title"] = "Invoice";
}

<div class="container py-4">
    <h1 class="mb-3">Invoice</h1>

    @if (TempData["InvoiceMessage"] != null)
    {
        <div class="alert alert-info" role="alert" data-auto-dismiss="true">
            @TempData["InvoiceMessage"]
        </div>
    }

    <p class="mb-1"><strong>Invoice No:</strong> @Model.InvoiceNumber</p>
    <p class="mb-4"><strong>Date:</strong> @Model.InvoiceDate.ToLocalTime().ToString("g")</p>

    <div class="row g-4 mb-4">
        <div class="col-12 col-md-6">
            <h5>Customer</h5>
            <p class="mb-1">@Model.FullName</p>
            <p class="mb-1">@Model.Address</p>
            <p class="mb-1">@Model.EmailAddress</p>
            <p class="mb-0">@Model.PhoneNumber</p>
        </div>
        <div class="col-12 col-md-6">
            <h5>Payment</h5>
            <p class="mb-0">@Model.PaymentMethod</p>
        </div>
    </div>

    <div class="table-responsive">
        <table class="table align-middle">
            <thead>
                <tr>
                    <th>Product</th>
                    <th class="text-end">Quantity</th>
                    <th class="text-end">Unit Price</th>
                    <th class="text-end">Line Total</th>
                </tr>
            </thead>
            <tbody>
                @foreach (var item in Model.Items)
                {
                    <tr>
                        <td>@item.Name</td>
                        <td class="text-end">@item.Quantity</td>
                        <td class="text-end">@item.Price.ToString("C")</td>
                        <td class="text-end">@((item.Price * item.Quantity).ToString("C"))</td>
                    </tr>
                }
            </tbody>
            <tfoot>
                <tr>
                    <th colspan="3" class="text-end">Total</th>
                    <th class="text-end">@Model.Total.ToString("C")</th>
                </tr>
            </tfoot>
        </table>
    </div>

    <div class="d-flex align-items-center gap-2">
        <a asp-controller="Home" asp-action="Index" class="btn btn-outline-primary">Back to home</a>
        <form asp-controller="Cart" asp-action="SendEmail" method="post" class="m-0">
            @Html.AntiForgeryToken()
            <button type="submit" class="btn btn-outline-success">Send invoice email</button>
        </form>
    </div>
</div>


\---

mODELS for Checkout:
CHECKOUTVIEWMODEL:
using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;

public class CheckoutViewModel
{
    public bool UseSavedProfile { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string PaymentMethod { get; set; } = "Invoice";
}

\---

nnamespace MyWebStore.Models.ViewModel;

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

\---

CART SERVICE  -ADD THIS SERVICE TO PROGRAM.CS
// Register the cart service for dependency injection
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();
ICARTSERVICE:using MyWebStore.Models;

namespace MyWebStore.Services.CartService;
public interface ICartService
{
    Task AddToCartAsync(int productId);
    void RemoveFromCart(int productId);
    List<CartItem> GetCartItems();
    bool IncreaseQuantity(int productId);
    bool DecreaseQuantity(int productId);
    void ClearCart();
}
CARTSERVICE:
using MyWebStore.Models;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Extensions;

namespace MyWebStore.Services.CartService;

/// <summary>
/// The CartService class implements the ICartService interface and provides methods for managing the shopping cart functionality in the application.
/// </summary>
public class CartService : ICartService
  {
    private const string CartSessionKey = "Cart";
    private readonly IProductRepository _productRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    
        public CartService(IProductRepository productRepository, IHttpContextAccessor httpContextAccessor)
        {
            _productRepository = productRepository;
            _httpContextAccessor = httpContextAccessor;
        }

    // The AddToCartAsync method takes a product ID as input, retrieves the corresponding product from the repository, 
    // and adds it to the cart stored in the session. If the product is already in the cart, it increments the quantity. Finally, it saves the updated cart back to the session.
    public async Task AddToCartAsync(int productId)
    {
        Product? productToAdd= await _productRepository.GetProductByIdAsync(productId);
        if (productToAdd == null)        {
            throw new ArgumentException($"Product with ID {productId} not found.");
        }
        
        List<CartItem> cart = GetCartItemsFromSession();
        CartItem? existingItem = cart.FirstOrDefault(item => item.ProductId == productId);

        if (existingItem==null)
        {
            cart.Add(new CartItem
            {
                ProductId = productToAdd.Id,
                Name = productToAdd.Name,
                Price = productToAdd.Price,
                ImageUrl = productToAdd.ImageUrl,
                Quantity = 1
            });
        }
        else
        {
            existingItem.Quantity++;
        }
        SaveCartItemsToSession(cart);
    }

    // The RemoveFromCart method takes a product ID as input, retrieves the current cart from the session, and 
    // removes the corresponding item from the cart if it exists. Finally, it saves the updated cart back to the session.
    public void RemoveFromCart(int productId)
    {
        List<CartItem> cart = GetCartItemsFromSession();
        CartItem? itemToRemove = cart.FirstOrDefault(item => item.ProductId == productId);
        if (itemToRemove != null)
        {
            cart.Remove(itemToRemove);
            SaveCartItemsToSession(cart);
        }
    }

    // The GetCartItems method retrieves the current list of cart items from the session. If there are no items in the session, it returns an empty list.
    public List<CartItem> GetCartItems()
    {
        return GetCartItemsFromSession();
    }

    // The IncreaseQuantity method increases quantity of a specific item in the cart.
    public bool IncreaseQuantity(int productId)
    {
        List<CartItem> cart= GetCartItemsFromSession();
        CartItem? item= cart.FirstOrDefault(i=>i.ProductId == productId);
        if (item != null)        {
            item.Quantity++;
            SaveCartItemsToSession(cart);
            return true;
        }
        return false;
    }

    // The DecreaseQuantityAsync method decreases the quantity of a specific item in the cart. If the quantity is greater than 1, 
    // it decrements the quantity; otherwise, it removes the item from the cart. Finally, it saves the updated cart back to the session.
    public bool DecreaseQuantity(int productId)
    {
          List<CartItem> cart= GetCartItemsFromSession();
        CartItem? item= cart.FirstOrDefault(i=>i.ProductId == productId);
        if (item != null)        
        {
            if(item.Quantity > 1)
            {
                item.Quantity--;  
            } 
            else
            {
                cart.Remove(item);
            }
             SaveCartItemsToSession(cart);
             return true;
        }
        return false;
    }

    // The ClearCart method clears all items from the cart by saving an empty list of cart items to the session.
    public void ClearCart()
    {
        SaveCartItemsToSession(new List<CartItem>());
    }

    // This method retrieves the current list of cart items from the session. 
    private List<CartItem> GetCartItemsFromSession()
    {
        return _httpContextAccessor.HttpContext?.Session.GetObject<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
    }

    // This method saves the provided list of cart items to the session. 
    private void SaveCartItemsToSession(List<CartItem> cart)
    {
        _httpContextAccessor.HttpContext?.Session.SetObject(CartSessionKey, cart);
    }
    
}

 

## }

LAYOUT  -> at top of the file:

<!DOCTYPE html>

@using MyWebStore.Extensions

@inject IHttpContextAccessor HttpContextAccessor

@{

    var cart = HttpContextAccessor.HttpContext?.Session.GetObject<List<MyWebStore.Models.ViewModel.CartItem>>("Cart") ?? new List<MyWebStore.Models.ViewModel.CartItem>();

    var cartCount = cart.Sum(x => x.Quantity);

 }

then

\-> add cart icon after home/privacy :   @* This cart icon is dynamically updated based on the session cart count*@
                        <li class="nav-item ms-sm-auto">
                            <a class="nav-link text-dark" asp-controller="Cart" asp-action="Index" title="Cart">
                                🛒 Cart (@cartCount)
                            </a>
                        </li>

\---

7-PRODUCTADMINCONTROLLER - CRUD FUNCTIONS  ADD-UPDATE-DELETE

productadmin CONTROLLER icerisinde type repository kullanildigindan 
TYPE REPOSITORY     su sekilde:
using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.TypeRepo;

/// <summary>
/// The TypeRepository class is responsible for handling data operations related to types in the web store. 
/// It implements the ITypeRepository interface and uses the AppDbContext to interact with the database
/// </summary>
public class TypeRepository:ITypeRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<TypeRepository> _logger;

      public TypeRepository(AppDbContext context, ILogger<TypeRepository> logger)
      {
        _context = context;
        _logger = logger;
      }

    //Adds a new type to the database asynchronously.
    public async Task AddTypeAsync(MyWebStore.Models.Entities.Type type)
    {
        try
        {
            await _context.Types.AddAsync(type);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while adding a new type.");
            throw;
        }
    }

    //Retrieves all types from the database asynchronously.
    public async Task<IEnumerable<MyWebStore.Models.Entities.Type>> GetAllTypesAsync()
    {
        try
        {
            return await _context.Types.AsNoTracking().ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving types.");
            throw;
        }
    }

    //Deletes a type by its ID from the database asynchronously.
    public async Task DeleteTypeByIdAsync(int id)
    {
        try
        {
            MyWebStore.Models.Entities.Type? type= await _context.Types.FindAsync(id);
            if (type != null)            {
                _context.Types.Remove(type); //or we can write _context.Types.Where(t=>t.Id==id).ExecuteDeleteAsync() without SaveChangesAsync() because ExecuteDeleteAsync() will directly execute the delete command in the database without tracking the entities in the context.
                await _context.SaveChangesAsync();
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occured while deleting type with ID {TypeId}.",id);
            throw;
        }
    }
}
-----------
*** ama typerepository icinde bir tek GetAllTypesAsync isimli metod kullaniliyor. diger metodlar silinebilir ihtiyac olmazsa
-------------

ProductAdminController:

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
        var products = (await _productRepository.GetAllProductsAsync()).ToList();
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
------------

Product Repository
you can find product repo: step 4- REPOSITORIES

\-------

ProductService:
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Models.Enums;
using MyWebStore.Models;

namespace MyWebStore.Services.ProductService;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly AppDbContext _context;

    public ProductService(IProductRepository productRepository, AppDbContext context)
    {
        _productRepository = productRepository;
        _context = context;
    }

    public async Task<UpdateEnum> UpdateProductAsync(Product product)
    {
        var existingProduct = await _productRepository.GetProductByIdAsync(product.Id);
        if (existingProduct == null)
        {
            return UpdateEnum.NotFound;
        }

        if (existingProduct.Name == product.Name &&
            existingProduct.Description == product.Description &&
            existingProduct.Price == product.Price &&
            existingProduct.ImageUrl == product.ImageUrl &&
            existingProduct.TypeId == product.TypeId)
        {
            return UpdateEnum.NoChanges;
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.ImageUrl = product.ImageUrl;
        existingProduct.TypeId = product.TypeId;

        _context.Products.Update(existingProduct);
        await _context.SaveChangesAsync();

        return UpdateEnum.Updated;
    }

}
-------

Enum folder+ class under Models folder:
namespace MyWebStore.Models.Enums;
// This enum is used to indicate the result of an update operation, such as updating a product or user information.
public enum UpdateEnum
{
    NoChanges = 0,
    Updated = 1,
    NotFound = 2
}
-------
PRODUCT VIEW  pRODUCTaDMIN (Index)
@model IEnumerable<MyWebStore.Models.Entities.Product>
@using System.Collections.Generic
@{
    ViewData["Title"] = "Product Management";
    var typeNames = ViewBag.TypeNames as Dictionary<int, string> ?? new Dictionary<int, string>();
}

<div class="container py-4">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h1 class="h3 mb-0">Product Management</h1>
        <a asp-action="Create" class="btn btn-primary">Add New Product</a>
    </div>

    @if (TempData["AdminMessage"] != null)
    {
        <div class="alert alert-success" role="alert" data-auto-dismiss="true">
            @TempData["AdminMessage"]
        </div>
    }

    @if (Model.Any())
    {
        <div class="table-responsive">
            <table class="table table-striped align-middle">
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Category</th>
                        <th>Price</th>
                        <th class="text-end">Actions</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var product in Model)
                    {
                        <tr>
                            <td>@product.Name</td>
                            <td>@(typeNames.TryGetValue(product.TypeId, out var categoryName) ? categoryName : "-")</td>
                            <td>@product.Price.ToString("C")</td>
                            <td class="text-end">
                                <a asp-action="Edit" asp-route-id="@product.Id" class="btn btn-sm btn-outline-secondary">Edit</a>
                                <form asp-action="Delete" asp-route-id="@product.Id" method="post" class="d-inline" onsubmit="return confirm('Are you sure you want to delete this product?');">
                                    @Html.AntiForgeryToken()
                                    <button type="submit" class="btn btn-sm btn-outline-danger">Delete</button>
                                </form>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    }
    else
    {
        <div class="alert alert-info">No products found.</div>
    }
</div>

\------------------

UPSERT VIEW FOR PRODUCTADMIN CONTROLLER
@model MyWebStore.Models.Entities.Product

@{
    var isEdit = string.Equals(ViewData["FormMode"]?.ToString(), "Edit", StringComparison.OrdinalIgnoreCase);
    var pageTitle = isEdit ? "Edit Product" : "Add Product";
    var submitText = isEdit ? "Update" : "Save";
    var formAction = isEdit ? "Edit" : "Create";
    ViewData["Title"] = pageTitle;
}

<div class="container py-4">
    <h1 class="h3 mb-3">@pageTitle</h1>

    <form asp-action="@formAction" method="post" class="row g-3">
        @* CSRF protection token for secure form posts. *@
        @Html.AntiForgeryToken()
        @* Shows model-level validation errors. *@
        <div asp-validation-summary="ModelOnly" class="text-danger"></div>

        @if (isEdit)
        {
            <input asp-for="Id" type="hidden" />
        }

        <div class="col-12">
            <label asp-for="Name" class="form-label"></label>
            <input asp-for="Name" class="form-control" />
            <span asp-validation-for="Name" class="text-danger"></span>
        </div>

        <div class="col-12 col-md-6">
            <label asp-for="Price" class="form-label"></label>
            <input asp-for="Price" class="form-control" />
            <span asp-validation-for="Price" class="text-danger"></span>
        </div>

        <div class="col-12 col-md-6">
            <label asp-for="TypeId" class="form-label">Category</label>
            <select asp-for="TypeId" asp-items="ViewBag.TypeOptions" class="form-select">
                <option value="">Select category</option>
            </select>
            <span asp-validation-for="TypeId" class="text-danger"></span>
        </div>

        <div class="col-12">
            <label asp-for="ImageUrl" class="form-label"></label>
            <input asp-for="ImageUrl" class="form-control" />
            <span asp-validation-for="ImageUrl" class="text-danger"></span>
        </div>

        <div class="col-12">
            <label asp-for="Description" class="form-label"></label>
            <textarea asp-for="Description" class="form-control" rows="3"></textarea>
            <span asp-validation-for="Description" class="text-danger"></span>
        </div>

        <div class="col-12 d-flex gap-2">
            <button type="submit" class="btn btn-primary">@submitText</button>
            <a asp-action="Index" class="btn btn-outline-secondary">Cancel</a>
        </div>
    </form>
</div>
@* client side validation*@
@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
----------------


8-STATISTIK CONTORLLER

using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models;
using MyWebStore.Repositories.StatisticRepo;

namespace MyWebStore.Controllers;

/// <summary>
/// The StatisticsController is responsible for handling requests related to statistical data about products and orders in the web store. 
/// It retrieves data such as top-selling products, least-selling products, and recent orders to provide insights into sales performance. 
/// The controller uses an IStatisticsRepository to access the necessary data from the database and passes it to the view for display.
/// </summary>
public class StatisticsController : Controller
{
    private readonly IStatisticsRepository _statisticsRepository;

    public StatisticsController(IStatisticsRepository statisticsRepository)
    {
        _statisticsRepository = statisticsRepository;
    }

    // The Index action method retrieves statistical data about top-selling products, least-selling products, and recent orders from the last month.
    public async Task<IActionResult> Index(int currentPage = 1)
    {
        currentPage = Math.Max(currentPage, 1);

        int totalPages = await _statisticsRepository.TotalPagesCountAsync();

        if (totalPages > 0 && currentPage > totalPages)
        {
            currentPage = totalPages;
        }

        StatisticsViewModel statisticViewModel = new()
        {
            TopSellingProducts = await _statisticsRepository.GetTopSellingProductsAsync(),
            LeastSellingProducts = await _statisticsRepository.GetLeastSellingProductsAsync(),
            LastMonthOrders = await _statisticsRepository.GetLastMonthOrdersAsync(currentPage),
            TotalPages = totalPages,
            CurrentPage = currentPage
        };

        return View(statisticViewModel);
    }
}

\-----------

\--STATISTIK REPOSITORY:
using Microsoft.EntityFrameworkCore;
using MyWebStore.Models;

namespace MyWebStore.Repositories.StatisticRepo;
/// <summary>
/// The StatisticsRepository class provides methods to retrieve statistical data about product sales and recent orders from the database. 
/// The repository uses Entity Framework Core to query the database and return results in the form of ProductSales and RecentOrder view models. 
/// </summary>
public class StatisticsRepository : IStatisticsRepository
{
	private readonly AppDbContext _context;
	private readonly ILogger<StatisticsRepository> _logger;
	private const int LastMonthOrdersPageSize = 10;
	private const int RecentOrdersMonthsRange = 1;//if you want to change the range of recent orders, you can adjust this constant to the desired number. In this case it is 1 month.
	//DateTime fourWeeksAgo = DateTime.UtcNow.AddDays(-28); // Calculate the date four weeks ago from the current date
	public StatisticsRepository(AppDbContext context, ILogger<StatisticsRepository> logger)
	{
		_context = context;
		_logger = logger;
	}

    // Retrieves top 5 selling products based on total sold quantity.
	public async Task<List<ProductSales>> GetTopSellingProductsAsync()
	{
		try
		{
			return await _context.OrderDetails
				.AsNoTracking()
				.Include(detail => detail.Product)
				.GroupBy(detail => detail.Product.Name)
				.Select(group => new ProductSales
				{
					ProductName = group.Key,
					TotalSoldQuantity = group.Sum(item => item.Quantity),
					OrderCount = group.Select(item => item.OrderId).Distinct().Count()
				})
				.OrderByDescending(item => item.TotalSoldQuantity)
				.ThenBy(item => item.ProductName)
				.Take(5)
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving top selling products.");
			throw;
		}
	}

    // Retrieves least 5 selling products based on total sold quantity.
	public async Task<List<ProductSales>> GetLeastSellingProductsAsync()
	{
		try
		{
			return await _context.OrderDetails
				.AsNoTracking()
				.Include(detail => detail.Product)
				.GroupBy(detail => detail.Product.Name)
				.Select(group => new ProductSales
				{
					ProductName = group.Key,
					TotalSoldQuantity = group.Sum(item => item.Quantity),
					OrderCount = group.Select(item => item.OrderId).Distinct().Count()
				})
				.OrderBy(item => item.TotalSoldQuantity)
				.ThenBy(item => item.ProductName)
				.Take(5)
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving least selling products.");
			throw;
		}
	}

    // Retrieves recent orders from the last month, including order ID, date, user ID, and total amount.
	public async Task<List<RecentOrder>> GetLastMonthOrdersAsync(int currentPage = 1)
	{
		try
		{
			DateTime oneMonthAgo = DateTime.UtcNow.AddMonths(-RecentOrdersMonthsRange);
            //DateTime fourWeeksAgo = DateTime.UtcNow.AddDays(-28); // Calculate the date four weeks ago from the current date

			int totalPages = await TotalPagesCountAsync();
			if (totalPages == 0)
			{
				return new List<RecentOrder>();
			}

			currentPage = Math.Max(currentPage, 1);
			if (currentPage > totalPages)
			{
				currentPage = totalPages;
			}

			return await _context.Orders
				.AsNoTracking()
				.Where(order => order.OrderDate >= oneMonthAgo)
				.OrderByDescending(order => order.OrderDate)
				.Skip((currentPage - 1) * LastMonthOrdersPageSize)
				.Take(LastMonthOrdersPageSize)
				.Select(order => new RecentOrder
				{
					OrderId = order.Id,
					OrderDate = order.OrderDate,
					UserId = order.UserId,
					Total = order.Total
				})
				.ToListAsync();
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "An error occurred while retrieving last month orders.");
			throw;
		}
	}

	// Calculates the total number of pages for recent orders based on the total count of orders in the last month and the defined page size.
	public async Task<int> TotalPagesCountAsync()
	{
		DateTime oneMonthAgo = DateTime.UtcNow.AddMonths(-RecentOrdersMonthsRange);
		try
		{
			int totalOrderCount = await _context.Orders
				.AsNoTracking()
				.Where(order => order.OrderDate >= oneMonthAgo)
				.CountAsync();

			return (int)Math.Ceiling(totalOrderCount / (double)LastMonthOrdersPageSize);
		}
		catch(Exception ex)
		{
			_logger.LogError(ex, "An error occurred while calculating last month orders page count.");
			throw;
		}
	}
}

\---------------

\--STATISTIK VIEW.
@model MyWebStore.Models.ViewModel.StatisticsViewModel

@{
    ViewData["Title"] = "Statistics";
}

<div class="container py-4">
    <h1 class="mb-4">Statistics</h1>

    <div class="row g-4 mb-4">
        <div class="col-12 col-lg-6">
            <div class="card h-100">
                <div class="card-header">Top 5 Best-Selling Products</div>
                <div class="card-body p-0">
                    @if (Model.TopSellingProducts.Any())
                    {
                        <div class="table-responsive">
                            <table class="table mb-0 align-middle">
                                <thead>
                                    <tr>
                                        <th>Product</th>
                                        <th class="text-end">Sold Qty</th>
                                        <th class="text-end">Orders</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @foreach (var item in Model.TopSellingProducts)
                                    {
                                        <tr>
                                            <td>@item.ProductName</td>
                                            <td class="text-end">@item.TotalSoldQuantity</td>
                                            <td class="text-end">@item.OrderCount</td>
                                        </tr>
                                    }
                                </tbody>
                            </table>
                        </div>
                    }
                    else
                    {
                        <div class="p-3 text-muted">No sales data found.</div>
                    }
                </div>
            </div>
        </div>

        <div class="col-12 col-lg-6">
            <div class="card h-100">
                <div class="card-header">Top 5 Least-Selling Products</div>
                <div class="card-body p-0">
                    @if (Model.LeastSellingProducts.Any())
                    {
                        <div class="table-responsive">
                            <table class="table mb-0 align-middle">
                                <thead>
                                    <tr>
                                        <th>Product</th>
                                        <th class="text-end">Sold Qty</th>
                                        <th class="text-end">Orders</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @foreach (var item in Model.LeastSellingProducts)
                                    {
                                        <tr>
                                            <td>@item.ProductName</td>
                                            <td class="text-end">@item.TotalSoldQuantity</td>
                                            <td class="text-end">@item.OrderCount</td>
                                        </tr>
                                    }
                                </tbody>
                            </table>
                        </div>
                    }
                    else
                    {
                        <div class="p-3 text-muted">No sales data found.</div>
                    }
                </div>
            </div>
        </div>
    </div>

    <div class="card">
        <div class="card-header">Orders in the Last Month</div>
        <div class="card-body p-0">
            @if (Model.LastMonthOrders.Any())
            {
                <div class="table-responsive">
                    <table class="table mb-0 align-middle">
                        <thead>
                            <tr>
                                <th>Order Id</th>
                                <th>Date</th>
                                <th>User Id</th>
                                <th class="text-end">Total</th>
                            </tr>
                        </thead>
                        <tbody>
                            @foreach (var order in Model.LastMonthOrders)
                            {
                                <tr>
                                    <td>@order.OrderId</td>
                                    <td>@order.OrderDate.ToLocalTime().ToString("g")</td>
                                    <td>@order.UserId</td>
                                    <td class="text-end">@order.Total.ToString("C")</td>
                                </tr>
                            }
                        </tbody>
                    </table>
                </div>

                @if (Model.TotalPages > 1)
                {
                    <div class="p-3 border-top d-flex justify-content-between align-items-center">
                        <span class="text-muted">Page @Model.CurrentPage of @Model.TotalPages</span>
                        <nav aria-label="Recent orders pages">
                            <ul class="pagination pagination-sm mb-0">
                                <li class="page-item @(Model.CurrentPage <= 1 ? "disabled" : "")">
                                    <a class="page-link"
                                       asp-action="Index"
                                       asp-route-currentPage="@(Model.CurrentPage - 1)">Previous</a>
                                </li>
                                <li class="page-item @(Model.CurrentPage >= Model.TotalPages ? "disabled" : "")">
                                    <a class="page-link"
                                       asp-action="Index"
                                       asp-route-currentPage="@(Model.CurrentPage + 1)">Next</a>
                                </li>
                            </ul>
                        </nav>
                    </div>
                }
            }
            else
            {
                <div class="p-3 text-muted">No orders found in the last month.</div>
            }
        </div>
    </div>
</div>

\---

LAYOUT: right before renderbody()/ main tags add this:

  @* This sidebar is for reports - statistical information*@
            <aside class="col-12 col-md-3 col-lg-2 border-end bg-light admin-sidebar py-3">
                <h6 class="text-uppercase text-muted px-2">Report</h6>
                <ul class="nav flex-column">
                    <li class="nav-item">
                        <a class="nav-link text-dark" asp-controller="ProductAdmin" asp-action="Index">Product List</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link text-dark" asp-controller="Statistics" asp-action="Index">Statistics</a>
                    </li>
                </ul>
            </aside>
----------------


9-KUNDENKONTO ACCOUNTCONTROLLER

###### simdiki adimimiz: Bieten Sie dem Benutzer an, ein Kundenkonto zu erstellen, um beim  nächsten Mal nicht alle Daten wieder ausfüllen zu müssen . Implemetieren Sie diese Aufgabe seklinde soru daha var sinav sorusunda bizim projemiz de bu talebe de karsilik verebilecek sekilde gelistirelim. ama basit ve sade olsun .

###### dotnet add .\\MyWebStore\\MyWebStore.csproj package BCrypt.Net-Next  TERMINALDE

Models folder -> ViewModel folder->LoginViewModel \& RegisterViewModel
using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;
/// <summary>
/// Represents the data required for a user to log in.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Email name is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]// This attribute specifies that the input should be treated as a password
    //[StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    //This attribute enforces a minimum length of 6 characters for the password and a maximum length of 100 characters.
    public string Password { get; set; } = string.Empty;
}
****
using System.ComponentModel.DataAnnotations;

namespace MyWebStore.Models.ViewModel;
public class RegisterViewModel:LoginViewModel
{
    [Display(Name = "Full Name")]// This will be the label for the input field in the registration form
    [Required(ErrorMessage = "Full name is required.")]
    //[StringLength(50,MinimumLength =2 , ErrorMessage = "User name cannot exceed 50 characters.")]  //max length=50, min length=2 min can be neglected if we want to allow single character user names
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
    [Required(ErrorMessage = "Address is required.")]
     [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
    public string Address { get; set; } = string.Empty;
    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string PhoneNumber { get; set; } = string.Empty;

   /* [Required(ErrorMessage = "Role is required.")]
    public bool IsAdmin { get; set; } = false;// Default to false for regular users, can be set to true for admin users--// this can be added to the registration form 
    // if we want to allow users to register as admins. And if we need login for admins.   */
}
--------------------

ACCOUNT CONTROLLER:
using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models.ViewModel;
using MyWebStore.Services.Auth;

namespace MyWebStore.Controllers;

/// <summary>
/// The AccountController is responsible for handling user authentication and account management functionalities in the web store.
/// It provides actions for user login, logout, and registration, and manages user sessions using HTTP context.
/// </summary>
public class AccountController : Controller
{
    private readonly IUserService _userService;

    public AccountController(IUserService userService)
    {
        _userService = userService;
    }

    // The Login action method displays the login form to the user.
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // The Login action method processes the login form submission, validates the user credentials, and manages the user session upon successful login.
    [HttpPost]
    [ValidateAntiForgeryToken]//this attribute is used to prevent Cross-Site Request Forgery (CSRF) attacks by ensuring that the form submission is coming from the same site
                              // and not from a malicious third-party site.
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        bool loginResult = await _userService.LoginAsync(model);
        if (!loginResult)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        TempData["AccountMessage"] = "Logged in successfully.";
        return RedirectToAction("Index", "Home");
    }

    // The Logout action method clears the user session and redirects to the home page with a logout success message.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove("CurrentUserId");
        TempData["AccountMessage"] = "Logged out successfully.";
        return RedirectToAction("Index", "Home");
    }

    // The Register action method displays the registration form to the user.
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // The Register action method processes the registration form submission, validates the user input, and creates a new user account upon successful validation.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        bool registerResult = await _userService.RegisterAsync(model);
        if (!registerResult)
        {
            ModelState.AddModelError(nameof(model.Email), "This email address is already in use.");
            return View(model);
        }

        TempData["AccountMessage"] = "Account created successfully.";
        return RedirectToAction("Index", "Home");
    }
}

\---------

UserRepository


using MyWebStore.Models;
using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Repositories.UserRepo;

public class UserRepository:IUserRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(AppDbContext context, ILogger<UserRepository> logger)
    {
        _context=context;
        _logger=logger;
    }

    // Adds a new user to the database asynchronously.
    public async Task AddUserAsync(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while adding a new user.");
            throw;
        }
    }

    // Retrieves a user by its ID from the database asynchronously.
    public async Task<User?> GetUserByIdAsync(int id)
    {
        try
        {
            return await _context.Users.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"An error occurred while retrieving user with ID {UserId}.", id);
            throw;
        }
    }

    // Updates an existing user in the database asynchronously.
    public async Task UpdateUserAsync(User user)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while updating user with ID {UserId}.", user.Id);
            throw;
        }
    }
    
    // Deletes a user by its ID from the database asynchronously.
    public async Task DeleteUserByIdAsync(int id)
    {
        try
        {
            User? user=await _context.Users.FindAsync(id);
            if(user!=null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while deleting user with ID {UserId}.",id);
            throw;
        }
    }

    // Retrieves all users from the database asynchronously.
    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        try
        {
            return await _context.Users.AsNoTracking().ToListAsync();
        }
        catch(Exception ex)
        {
            _logger.LogError(ex,"An error occured while retrieving users.");
            throw;
        }
    }

    // Retrieves a user by its email from the database asynchronously.
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            return await _context.Users.AsNoTracking().FirstOrDefaultAsync(user=>user.Email==email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving user with email {UserEmail}.", email);
            throw;
        }
    }
}

\---

UserService     

 -- bu service i program.cs e ekle.
using MyWebStore.Models;
using MyWebStore.Repositories.UserRepo;


/// <summary>
/// The UserService class implements the IUserService interface and provides methods for user authentication and registration.
/// It interacts with the IUserRepository to perform database operations related to user management and uses HTTP context to manage user sessions. 
/// </summary>
namespace MyWebStore.Services.Auth;
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger, AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _logger = logger;
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    // The LoginAsync method validates user credentials and manages the user session upon successful login.
    public async Task<bool> LoginAsync(LoginViewModel model)
    {
        try
        {
            User? user = await _userRepository.GetUserByEmailAsync(model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                _logger.LogInformation("Login failed. Invalid credentials for email {Email}.", model.Email);
                return false;
            }

            if (_httpContextAccessor.HttpContext == null)// This check ensures that there is an active HTTP context available before attempting to set session data. 
            {
                throw new InvalidOperationException("No active HTTP context is available for login session handling.");
            }

            _httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);//adds the user's ID to the session
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during login for email {Email}.", model.Email);
            throw;
        }
    }

    // The RegisterAsync method validates user input, creates a new user account, and manages the user session upon successful registration.
    public async Task<bool> RegisterAsync(RegisterViewModel model)
    {
        try
        {
            User? existingUser = await _userRepository.GetUserByEmailAsync(model.Email);
            if (existingUser != null)
            {
                return false;
            }

            User user = new()
            {
                Username = model.UserName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                IsAdmin = false, //if we add IsAdmin to RegisterViewModel, we can set this value based on the user's selection during registration.like model.IsAdmin
                Email = model.Email,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber
            };

            await _userRepository.AddUserAsync(user);

            if (_httpContextAccessor.HttpContext == null)
            {
                throw new InvalidOperationException("No active HTTP context is available for registration session handling.");
            }

            _httpContextAccessor.HttpContext.Session.SetInt32("CurrentUserId", user.Id);//adds the user's ID to the session
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during registration for email {Email}.", model.Email);
            throw;
        }
    }
}

\---

LAYOUT -> at top of the file:

<!DOCTYPE html>
@using MyWebStore.Extensions
@inject IHttpContextAccessor HttpContextAccessor
@{
    List<CartItem>? cart = HttpContextAccessor.HttpContext?.Session.GetObject<List<MyWebStore.Models.ViewModel.CartItem>>("Cart") ?? new List<MyWebStore.Models.ViewModel.CartItem>();
    int cartCount = cart.Sum(x => x.Quantity);
    int? currentUserId = HttpContextAccessor.HttpContext?.Session.GetInt32("CurrentUserId");
    bool isLoggedIn = currentUserId.HasValue;
}

then

\-> add account icon after cart icon :   @* This account dropdown is dynamically updated based on the user's login status *@
                        <li class="nav-item dropdown">
                            <a class="nav-link dropdown-toggle text-dark"
                               href="#"
                               id="accountDropdown"
                               role="button"
                               data-bs-toggle="dropdown"
                               aria-expanded="false">
                                👤
                            </a>
                            <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="accountDropdown">
                                @if (!isLoggedIn)
                                {
                                    <li><a class="dropdown-item" asp-controller="Account" asp-action="Login">Login</a></li>
                                    <li><a class="dropdown-item" asp-controller="Account" asp-action="Register">Register</a></li>
                                }
                                else
                                {
                                    <li>
                                        <form asp-controller="Account" asp-action="Logout" method="post" class="m-0">
                                            @Html.AntiForgeryToken()
                                            <button type="submit" class="dropdown-item">Logout</button>
                                        </form>
                                    </li>
                                }
                            </ul>
                        </li>
AFTER header(navbar) tags add alert to show if logged in/out :  
@if (TempData["AccountMessage"] != null)
    {
        <div class="container mt-2">
            <div class="alert alert-info py-2 mb-2" role="alert" data-auto-dismiss="true">
                @TempData["AccountMessage"]
            </div>
        </div>
    }

FAVICON
www.root icine favicon.png  ekle
LAYOUTCSHTML icerisinde head etiketi icine :

<link rel="icon" type="image/svg+xml" href="\~/favicon.svg" asp-append-version="true" /> ekledik 

10- EMAIL SERVICE:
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

    public async Task SendInvoiceEmailAsync(CheckoutInvoiceViewModel invoice)
    {
        string host = _configuration["Email:SmtpHost"] ?? string.Empty;
        string user = _configuration["Email:Username"] ?? string.Empty;
        string pass = _configuration["Email:Password"] ?? string.Empty;
        string from = _configuration["Email:From"] ?? user;

        int port = 587;
        _ = int.TryParse(_configuration["Email:Port"], out port);

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from))
        {
            throw new InvalidOperationException("Email settings are missing. Please configure Email:SmtpHost and Email:From.");
        }

        string body = $"Hello {invoice.FullName},\n\n" +
                      $"Your invoice has been created successfully.\n" +
                      $"Invoice Number: {invoice.InvoiceNumber}\n" +
                      $"Date: {invoice.InvoiceDate:g}\n" +
                      $"Total: {invoice.Total:C}\n\n" +
                      "Thank you for shopping with MyWebStore.";

        using var message = new MailMessage(from, invoice.EmailAddress)
        {
            Subject = $"MyWebStore Invoice {invoice.InvoiceNumber}",
            Body = body,
            IsBodyHtml = false
        };

        using var client = new SmtpClient(host, port)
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

appsettings.json:
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  },
  "Email": {
    "SmtpHost": "smtp.example.com",
    "Port": "587",
    "Username": "your-email@example.com",
    "Password": "your-app-password",
    "From": "your-email@example.com"
  }
}

11-SEARCH FUNCTION SUCHEN
HOMECONTROLLER icindeki index metoduna parametre search icin eklendi . eger search gereksizse :
 1- public async Task<IActionResult> Index(string? q)
    {
        IEnumerable<Product> products = await _productRepository.GetAllProductsAsync(q);
        ViewData["q"] = q;
        return View(products);
    }parametre sil, viewdata sil.
2-PRODUCTREPOSITORY icindeki :  public async Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null)  metodundan parametreyi kaldir ve ayrica try catch icindeki if  clause da kaldir . sadece else kismindaki ihtimal yeterli . 
3-Home icin olan index.cshtml kisminda:  
<div class="d-flex flex-column flex-md-row align-items-md-center justify-content-between gap-2 mb-2">
        <h1 class="mb-0">Products</h1>

        <form method="get" asp-controller="Home" asp-action="Index" class="d-flex align-items-center gap-2 ms-md-auto">
            <input type="text"
                   name="q"
                   class="form-control form-control-sm"
                   style="max-width: 220px;"
                   placeholder="Search products..." />
            <button type="submit" class="btn btn-sm btn-outline-secondary" title="Search" aria-label="Search">
                🔍
            </button>
        </form>
    </div> buradan sadece :  <h1 class="mb-0">Products</h1> kalmasi yeterli . 

-----------------------------------


eger ADMIN NORMAL USER LOGIN SYSTEM  isteniyorsa 
ve admin rolündeki kisi kullanici ekleyebilsin , istatistikleri sadece o görsün istiyorsak: ADIM ADIM NE YAPILACAGI 

1-Login sonrasi role bilgisini sessiona yaz
Dosya: MyWebStore/Services/UserService/UserService.cs
LoginAsync icinde CurrentUserId satirindan hemen sonra su satir olmali:

_httpContextAccessor.HttpContext.Session.SetString("CurrentUserRole", user.IsAdmin ? "Admin" : "User");

2-Logout sirasinda role bilgisini temizle
Dosya: MyWebStore/Controllers/AccountController.cs
Logout actioni icine CurrentUserId silme satirinin altina ekle:

HttpContext.Session.Remove("CurrentUserRole");

3-Session altyapisini kontrol et (zorunlu)
Dosya: MyWebStore/Program.cs
Su satirlar olmali:

AddDistributedMemoryCache
AddSession
AddHttpContextAccessor
UseSession

4-Layoutta admin kontrol degiskeni ekle
Dosya: MyWebStore/Views/Shared/_Layout.cshtml
Razor blokta isLoggedIn yanina su satiri ekle:

bool isAdmin = string.Equals(
HttpContextAccessor.HttpContext?.Session.GetString("CurrentUserRole"),
"Admin",
StringComparison.OrdinalIgnoreCase);

5-Sidebari sadece admin gorusun
Dosya: MyWebStore/Views/Shared/_Layout.cshtml
Aside blokunu su sekilde sar:

@if (isAdmin)
{
<aside ...>
...
</aside>
}

6-Sidebar icine Admin Register linki ekle
Dosya: MyWebStore/Views/Shared/_Layout.cshtml
Aside icindeki ul listesine ek bir li ekle:

<li class="nav-item"> <a class="nav-link text-dark" asp-controller="Account" asp-action="AdminRegister">Admin Register</a> </li>

7-RegisterViewModel icine IsAdmin ekle
Dosya: MyWebStore/Models/ViewModel/RegisterViewModel.cs
Class icine ekle:

[Display(Name = "Role: Admin?")]
public bool IsAdmin { get; set; } = false;

8-Public registeri guvenli tut (admin secimi burada olmasin)
Dosya: MyWebStore/Controllers/AccountController.cs
Register POST icinde service cagirmadan hemen once:

model.IsAdmin = false;

Boylece normal Register ekranindan kimse kendini admin yapamaz.

9-AccountController icine admin kontrol helperi ekle
Dosya: MyWebStore/Controllers/AccountController.cs
Class icine private helper ekle:

private bool IsAdminUser()
{
return string.Equals(
HttpContext.Session.GetString("CurrentUserRole"),
"Admin",
StringComparison.OrdinalIgnoreCase);
}

10-AccountController icine AdminRegister GET/POST ekle
Dosya: MyWebStore/Controllers/AccountController.cs

GET:[HttpGet]
public IActionResult AdminRegister()
{
    if (!IsAdminUser())
    {
        return RedirectToAction("Login");
    }

    return View(new RegisterViewModel());
}

POST:[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AdminRegister(RegisterViewModel model)
{
    if (!IsAdminUser())
    {
        return RedirectToAction("Login");
    }

    if (!ModelState.IsValid)
    {
        return View(model);
    }

    bool registerResult = await _userService.RegisterAsync(model);
    if (!registerResult)
    {
        ModelState.AddModelError(nameof(model.Email), "This email address is already in use.");
        return View(model);
    }

    TempData["AccountMessage"] = "User created successfully by admin.";
    return RedirectToAction("Index", "Home");
}

11-UserService RegisterAsync icinde IsAdmin mappingi
Dosya: MyWebStore/Services/UserService/UserService.cs
User olusturma kisminda:

IsAdmin = model.IsAdmin,

12-AdminRegister view olustur
Dosya: MyWebStore/Views/Account/AdminRegister.cshtml
Register sayfasinin aynisi olabilir, tek fark IsAdmin icin checkbox veya select koyman:

<div class="form-check"> <input asp-for="IsAdmin" class="form-check-input" /> <label asp-for="IsAdmin" class="form-check-label"></label> </div>
13-Kritik not (sinavda soyle)

Public Register her zaman normal user olusturur.
Admin rol secimi sadece AdminRegister ekraninda vardir.
Sidebar gorunurlugu sessiondaki CurrentUserRole ile kontrol edilir.
Controller tarafinda da admin kontrolu vardir (sadece UI gizleme yapilmadi).

-----------------------------------------------------------------------------

*****FILTER***** 

kaaategori ile filtreleme 
CATEGORY FILTER CATEGORY DROPDOWN SORTIERT MIT TYPE YOTIERT MIT CATEGORY
 PRODUCTREPOSITORY ICINDE :
public async Task<IEnumerable<Product>> GetAllProductsAsync(string? searchQuery = null, int? filterTypeId = null)
{
    try
    {
        IQueryable<Product> query = _context.Products
            .Include(p => p.Type)
            .AsNoTracking();

        // 1) Category filter
        if (filterTypeId.HasValue)
        {
            query = query.Where(p => p.TypeId == filterTypeId.Value);
        }

        // 2) Search term filter
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            string q = searchQuery.Trim();
            string pattern = $"%{q}%";

            query = query.Where(p =>
                EF.Functions.Like(p.Name, pattern) ||
                (p.Type != null && EF.Functions.Like(p.Type.Name, pattern)));
        }

        return await query.ToListAsync();
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "An error occurred while retrieving products. Search: {SearchQuery}, FilterTypeId: {FilterTypeId}", searchQuery, filterTypeId);
        throw;
    }
}
HOMECONTROLLER  TYPE DROPDOWN TYPE FILTER:
public async Task<IActionResult> Index(string? q, int? filter)
{
    var products = await _productRepository.GetAllProductsAsync(q, filter);
    
    var types = await _typeRepository.GetAllTypesAsync();
    ViewBag.TypeOptions = types.Select(t => new SelectListItem
    {
        Value = t.Id.ToString(),
        Text = t.Name,
        Selected = filter.HasValue && t.Id == filter.Value
    }).ToList();

    ViewBag.Query = q;
    ViewBag.SelectedFilter = filter;

    return View(products);
}
 home icin index.cshtml icinde:
<form method="get" asp-controller="Home" asp-action="Index" class="d-flex gap-2" id="filterForm">
    <input type="text" name="q" class="form-control" placeholder="Search..." />
    
    <select name="filter" class="form-select" onchange="document.getElementById('filterForm').submit()">
        <option value="">All Categories</option>
        @foreach (var type in (List<SelectListItem>)ViewBag.TypeOptions)
        {
            <option value="@type.Value" selected="@type.Selected">@type.Text</option>
        }
    </select>
    
    <button type="submit" class="btn btn-sm btn-outline-secondary">Filter</button>
</form>

----------------------------------------------

MY PROGRAM:CS FILE .
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Localization;
using MyWebStore.Middleware;
using MyWebStore.Models;
using MyWebStore.Repositories.ProductRepo;
using MyWebStore.Repositories.TypeRepo;
using MyWebStore.Repositories.UserRepo;
using MyWebStore.Repositories.OrderRepo;
using MyWebStore.Repositories.StatisticRepo;
using MyWebStore.Services.CartService;
using MyWebStore.Services.EmailService;
using MyWebStore.Services.ProductService;
using MyWebStore.Services.Auth;

var builder = WebApplication.CreateBuilder(args);

// Configure the database context to use SQLite with the connection string from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();// this allows the application to store session data in memory
builder.Services.AddSession(options=>        // Configure session options
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);// Set the session timeout to 30 minutes
    options.Cookie.HttpOnly = true;                // Make the session cookie HTTP-only for security, which means it cannot be accessed by client-side scripts
    options.Cookie.IsEssential = true;             // Make the session cookie essential for the application to function properly
});

// Register the repositories for dependency injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ITypeRepository, TypeRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IStatisticsRepository, StatisticsRepository>();
// Register the cart service for dependency injection
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddHttpContextAccessor(); // Register IHttpContextAccessor to access the current HTTP context, which is necessary for managing session data in the CartService

var app = builder.Build();

var supportedCultures = new[] { new CultureInfo("en-IE") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-IE"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

// Apply migrations and seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();// Apply any pending migrations
    SeedData.Initialize(context);// Seed the database with initial data
}


if (!app.Environment.IsDevelopment())
{
    app.UseHsts();// Use HTTP Strict Transport Security in production environment
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseRequestLocalization(localizationOptions);
app.UseRouting();
app.UseSession(); // Enable session middleware to manage user sessions
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
------------------------------------------------------------


Erstellen Sie eine Anforderungsliste , die von der Hostingumgebung erfüllt werden muss, um die Funktion und Sicherheit ihrer Seite zu gewährleisten?
(Bu web sitesini internette yayınlamak için sunucu ortamında hangi şartlar olmalı?”Yani: hangi teknik altyapı lazım ki site düzgün + güvenli çalışsın)

1. Sehr kurze Anforderungsliste (5 Punkte, einfaches Deutsch)



Der Server muss die richtige .NET-Version haben.

Die Website muss mit HTTPS laufen (SSL-Zertifikat).

Firewall muss aktiv sein, nur notwendige Ports sind offen.

Regelmäßige Backups für Datenbank und Dateien sind notwendig.

Updates und Sicherheits-Patches müssen regelmäßig gemacht werden.

2\) 1-Minute Sprechtext (projektbezogen)

Mein Projekt ist ein ASP.NET Core Webshop.

Für den Betrieb braucht die Hostingumgebung eine passende .NET-Laufzeit und einen stabilen Webserver.

Wichtig ist auch Sicherheit: HTTPS mit SSL-Zertifikat und eine aktive Firewall.

Die Daten müssen geschützt werden, deshalb brauchen wir regelmäßige Backups und Logging.

Außerdem müssen Betriebssystem und Software immer aktuell sein, damit Sicherheitslücken geschlossen werden.

So kann die Website stabil, sicher und zuverlässig für Kunden laufen.



3\) “Warum wichtig?” – 3 kısa savunma cümlesi (Deutsch)

Diese Anforderungen sind wichtig für Verfügbarkeit, Sicherheit und Datenschutz.

Ohne HTTPS, Firewall und Updates steigt das Risiko von Angriffen und Datenverlust.

Mit Backups und Monitoring kann man Fehler schnell erkennen und den Betrieb sichern.

