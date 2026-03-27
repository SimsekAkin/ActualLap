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
