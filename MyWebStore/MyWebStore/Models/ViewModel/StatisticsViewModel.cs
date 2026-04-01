namespace MyWebStore.Models.ViewModel;

/// <summary>
/// Aggregates all datasets required by the statistics dashboard view.
/// </summary>
public class StatisticsViewModel
{
    public List<ProductSales> TopSellingProducts { get; set; } = []; // Top 5 products by sold quantity.
    public List<ProductSales> LeastSellingProducts { get; set; } = []; // Bottom 5 products by sold quantity.
    public List<RecentOrder> LastFourWeeksOrders { get; set; } = []; // Orders placed in the most recent 28 days.
}

/// <summary>
/// Represents aggregated sales metrics for a single product.
/// Includes total quantity sold and number of distinct orders containing the product, used for both top and least selling product lists.
/// it will decided by the repository method whether it belongs to top or least selling category based on the total sold quantity.
/// </summary>
public class ProductSales
{
    public string ProductName { get; set; } = string.Empty; // Product display name.
    public int TotalSoldQuantity { get; set; } // Sum of sold units across orders.
    public int OrderCount { get; set; } // Number of distinct orders containing the product.
}

/// <summary>
/// Lightweight projection of recent order data for dashboard tables.
/// </summary>
public class RecentOrder
{
    public int OrderId { get; set; } // Order identifier.
    public DateTime OrderDate { get; set; } // Date/time when order was created.
    public int UserId { get; set; } // Customer ID reference.
    public decimal Total { get; set; } // Final order amount.
}