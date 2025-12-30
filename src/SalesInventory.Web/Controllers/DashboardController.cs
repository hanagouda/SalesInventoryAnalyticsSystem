using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Infrastructure.Interfaces;
using SalesInventory.Web.Models;
using System.Diagnostics;

namespace SalesInventory.Web.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class DashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var dashboardData = await dashboardService.GetDashboardDataAsync();
            return View(dashboardData);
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