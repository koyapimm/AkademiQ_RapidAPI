using System.Diagnostics;
using AkademiQRapidApi.Models;
using AkademiQRapidApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AkademiQRapidApi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeDashboardService _dashboard;

        public HomeController(ILogger<HomeController> logger, IHomeDashboardService dashboard)
        {
            _logger = logger;
            _dashboard = dashboard;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var vm = await _dashboard.BuildAsync(cancellationToken);
            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
