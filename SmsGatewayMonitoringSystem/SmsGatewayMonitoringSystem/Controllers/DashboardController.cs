using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;

namespace SmsGatewayMonitoringSystem.Controllers
{
    //[Authorize]
    public class DashboardController : Controller
    {
        private readonly DbService _db;

        public DashboardController(DbService db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = new DashboardVm();

            dashboard.Jobs = (
                await _db.Query<JobVm>(
                    "Portal_Health_Check",
                    new { }
                )).ToList();

            return View(dashboard);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorVm { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
