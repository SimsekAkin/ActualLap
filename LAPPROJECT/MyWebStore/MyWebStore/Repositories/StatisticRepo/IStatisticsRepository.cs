namespace MyWebStore.Repositories.StatisticRepo;

using MyWebStore.Models;

public interface IStatisticsRepository
{
	Task<List<ProductSales>> GetTopSellingProductsAsync();
	Task<List<ProductSales>> GetLeastSellingProductsAsync();
	Task<List<RecentOrder>> GetLastMonthOrdersAsync(int currentPage = 1);
	Task<int> TotalPagesCountAsync();
}