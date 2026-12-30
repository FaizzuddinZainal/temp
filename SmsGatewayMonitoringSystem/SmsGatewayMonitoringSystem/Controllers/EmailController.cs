using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;
using System.Diagnostics;

namespace SmsGatewayMonitoringSystem.Controllers
{
    public class EmailController : Controller
    {
        private readonly DbService _db;

        public EmailController(DbService db)
        {
            _db = db;
        }

        public IActionResult Queue()
        {
            return View();
        }

        public IActionResult Log()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Queue(
           [FromBody] DataTableRequest request)
        {
            var result = await _db.QueryPaged<EmailQueueVm>(
                "Portal_EmailQueue_Search",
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

        [HttpPost]
        public async Task<IActionResult> Log(
            //string? recipientEmail,
            //string? status,
            //DateTime? dateFrom,
            //DateTime? dateTo,
            //int pageNumber = 1,
            //int pageSize = 25)
            [FromBody] DataTableRequest request
        )
        {
            var result = await _db.QueryPaged<EmailLogVm>(
                "Portal_EmailLog_Search",
                //new
                //{
                //    RecipientEmail = recipientEmail,
                //    Status = status,
                //    DateFrom = dateFrom,
                //    DateTo = dateTo,
                //    PageNumber = pageNumber,
                //    PageSize = pageSize
                //});

                new
                {
                    PageOffset = request.Start,
                    PageLimit = request.Length
                });

            //ViewBag.PageNumber = pageNumber;
            //ViewBag.PageSize = pageSize;
            //ViewBag.TotalRecords = result.TotalRecords;
            //ViewBag.TotalPages = (int)Math.Ceiling(
            //    (double)result.TotalRecords / pageSize);

            //return View(result.Data);

            var response = new
            {
                draw = request.Draw, // DataTables draw count
                recordsTotal = result.TotalRecords, // Total records (without filtering)
                recordsFiltered = result.FilteredRecords, // Total records after filtering
                data = result.Data // Actual paginated data
            };
            return Json(response);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorVm { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
