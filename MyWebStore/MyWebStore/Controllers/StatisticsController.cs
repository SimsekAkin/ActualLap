using Microsoft.AspNetCore.Mvc;
using MyWebStore.Models;
using MyWebStore.Repositories.StatisticRepo;

namespace MyWebStore.Controllers;

/// <summary>
/// Displays read-only sales metrics for the admin/reporting page.
/// Aggregates datasets from <see cref="IStatisticsRepository"/> into one view model.
/// </summary>
public class StatisticsController : Controller
{
    private readonly IStatisticsRepository _statisticsRepository; // Data source for dashboard metrics.

    public StatisticsController(IStatisticsRepository statisticsRepository)
    {
        _statisticsRepository = statisticsRepository;
    }

    // GET: /Statistics/Index
    // Loads top sellers, least sellers, and recent orders (last 28 days).
    public async Task<IActionResult> Index()
    {
        StatisticsViewModel statisticViewModel = new()
        {
            TopSellingProducts = await _statisticsRepository.GetTopSellingProductsAsync(),// Fetch top 5 selling products.
            LeastSellingProducts = await _statisticsRepository.GetLeastSellingProductsAsync(),// Fetch bottom 5 selling products.
            LastFourWeeksOrders = await _statisticsRepository.GetLastFourWeeksOrdersAsync()// Fetch orders created in the most recent 28 days.
        };

        return View(statisticViewModel); // Render Views/Statistics/Index.cshtml.
    }
}
