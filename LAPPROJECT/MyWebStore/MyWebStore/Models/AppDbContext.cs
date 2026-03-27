using Microsoft.EntityFrameworkCore;

namespace MyWebStore.Models;
/// <summary>
/// The AppDbContext class is the database context for the web store application. 
/// It inherits from the DbContext class and contains DbSet properties for each of the models
/// The OnConfiguring method is overridden to specify the use of a SQLite database with the connection string "Data Source=app.db".
/// </summary>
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
