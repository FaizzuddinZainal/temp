using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Helpers;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;

namespace SmsGatewayMonitoringSystem.Controllers
{
    [Authorize]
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
                    PageLimit = request.Length,

                    SearchValue = request.SearchValue,
                    EmailType = request.EmailType
                });

            foreach (var item in result.Data)
            {
                item.CreatedDate =
                    StringHelper.LongDate(item.CreatedDate);

                item.EmailTypeDesc = StringHelper.GetEmailTypeDescription(item.EmailType);
            }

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
            [FromBody] DataTableRequest request
        )
        {
            DateTime? dateFrom = null;
            DateTime? dateTo = null;

            switch (request.DateFilter?.ToLower())
            {
                case "today":
                    dateFrom = DateTime.Today;
                    dateTo = DateTime.Today.AddDays(1);
                    break;

                case "7":
                    dateFrom = DateTime.Today.AddDays(-7);
                    dateTo = DateTime.Today.AddDays(1);
                    break;

                case "30":
                    dateFrom = DateTime.Today.AddDays(-30);
                    dateTo = DateTime.Today.AddDays(1);
                    break;

                case "all":
                default:
                    dateFrom = null;
                    dateTo = null;
                    break;
            }

            var result = await _db.QueryPaged<EmailLogVm>(
                "Portal_EmailLog_Search",
                new
                {
                    PageOffset = request.Start,
                    PageLimit = request.Length,
                    
                    SearchValue = request.SearchValue,
                    DateFrom = dateFrom,
                    DateTo = dateTo
                });

            foreach (var item in result.Data)
            {
                item.SentDateTime =
                    StringHelper.LongDate(item.SentDateTime);
            }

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
