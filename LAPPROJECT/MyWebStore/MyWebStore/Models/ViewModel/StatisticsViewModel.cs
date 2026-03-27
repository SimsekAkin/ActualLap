namespace MyWebStore.Models.ViewModel;

// The StatisticsViewModel class is a view model that encapsulates statistical data about products and orders for display in the statistics view.
public class StatisticsViewModel
{
    public List<ProductSales> TopSellingProducts { get; set; } = [];
    public List<ProductSales> LeastSellingProducts { get; set; } = [];
    public List<RecentOrder> LastMonthOrders { get; set; } = [];
    public int TotalPages { get; set; } // Total pages for recent orders pagination (last month orders)
    public int CurrentPage { get; set; } = 1; // Current page for recent orders pagination (default to page 1)
}

// The ProductSales class represents the sales data for a specific product.
public class ProductSales
{
    public string ProductName { get; set; } = string.Empty;
    public int TotalSoldQuantity { get; set; }
    public int OrderCount { get; set; }
}

// The RecentOrder class represents the details of a recent order.
public class RecentOrder
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public int UserId { get; set; }
    public decimal Total { get; set; }
}