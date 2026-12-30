using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;

namespace SmsGatewayMonitoringSystem.Controllers
{
    public class HealthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
