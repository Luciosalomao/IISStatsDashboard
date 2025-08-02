using IISStatsDashboard.Models;
using IISStatsDashboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace IISStatsDashboard.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IISStatsService _iisStatsService;
        private readonly IISLogsService _iisLogsService;

        public DashboardController(IISStatsService iisStatsService, IISLogsService iisLogsService)
        {
            _iisStatsService = iisStatsService;
            _iisLogsService = iisLogsService;
        }

        // Método para exibir a view
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentConnections = await _iisStatsService.GetCurrentConnectionsAsync();
            var cpuUsage = await _iisStatsService.GetCpuUsageAsync();
            var averageResponseTime = await _iisStatsService.GetAverageResponseTimeAsync();

            var dashboardStats = await _iisLogsService.GetDashboardStatsAsync(10);

            var stats = new DashboardStatsViewModel
            {
                CurrentConnections = (int)(currentConnections.HasValue ? currentConnections.Value : 0),
                CpuUsage = (int)(cpuUsage.HasValue ? cpuUsage.Value : 0),
                AverageResponseTime = (int)(averageResponseTime.HasValue ? averageResponseTime.Value : 0),
                MostAccessedUrls = dashboardStats.MostAccessedUrls.ToArray(),
                ActiveConnections = dashboardStats.ActiveConnections
            };

            return View(stats); // Exibe a view
        }

        // Método para retornar os dados do dashboard em formato JSON para a API
        [HttpGet("api/dashboardstats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var currentConnections = await _iisStatsService.GetCurrentConnectionsAsync();
            var cpuUsage = await _iisStatsService.GetCpuUsageAsync();
            var averageResponseTime = await _iisStatsService.GetAverageResponseTimeAsync();

            var dashboardStats = await _iisLogsService.GetDashboardStatsAsync(10);

            var stats = new
            {
                CurrentConnections = (int)(currentConnections.HasValue ? currentConnections.Value : 0),
                CpuUsage = (int)(cpuUsage.HasValue ? cpuUsage.Value : 0),
                AverageResponseTime = (int)(averageResponseTime.HasValue ? averageResponseTime.Value : 0),
                MostAccessedUrls = dashboardStats.MostAccessedUrls,
                ActiveConnections = dashboardStats.ActiveConnections
            };

            return Ok(stats); // Retorna os dados como JSON
        }
    }
}
