using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;
using System.Diagnostics;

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
            var dashboard =
                await _db.QueryFirstOrDefault<DashboardVm>(
                    "Portal_DashboardSummary",
                    new { });

            dashboard ??= new DashboardVm();

            dashboard.RecentEmails = (
                await _db.Query<EmailLogVm>(
                    "Portal_Recent",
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
