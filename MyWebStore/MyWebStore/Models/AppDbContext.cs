using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Models;
/// <summary>
/// Entity Framework Core database context for the MyWebStore application.
/// Exposes DbSet properties for all entities.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; } // Registered users.
    public DbSet<Product> Products { get; set; } // Products available in the shop.
    public DbSet<MyWebStore.Models.Entities.Type> Types { get; set; } // Product categories/types.
    public DbSet<Order> Orders { get; set; } // Order headers.
    public DbSet<OrderDetail> OrderDetails { get; set; } // Order line items.
        
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)// This method is called by the framework to configure the database connection.
    {
        optionsBuilder.UseSqlite("Data Source=app.db");// this defines the SQLite database file name and location. It will be created in the application root directory if it doesn't exist.
    }
}
