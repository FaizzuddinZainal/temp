using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;

namespace SmsGatewayMonitoringSystem.Controllers
{
    public class ArchiveController : Controller
    {
        private readonly DbService _db;

        public ArchiveController(DbService db)
        {
            _db = db;
        }

        public IActionResult AccConfirmation()
        {
            return View();
        }

        public IActionResult ECert()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ECert(
          [FromBody] DataTableRequest request)
        {
            var result = await _db.QueryPaged<ArchiveECertVm>(
                "Portal_ECert_Search",
                new
                {
                    PageOffset = request.Start,
                    PageLimit = request.Length
                });

            var response = new
            {
                draw = request.Draw,
                recordsTotal = result.TotalRecords,
                recordsFiltered = result.FilteredRecords,
                data = result.Data
            };
            return Json(response);
        }
    }
}
