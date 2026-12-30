using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Helpers;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;

namespace SmsGatewayMonitoringSystem.Controllers
{
    [Authorize]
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
        public async Task<IActionResult> ECert([FromBody] DataTableRequest request)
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

            var result = await _db.QueryPaged<ArchiveECertVm>(
                "Portal_ECert_Search",
                new
                {
                    PageOffset = request.Start,
                    PageLimit = request.Length,

                    SearchValue = request.SearchValue,
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    EmailType  = request.EmailType
                });

            foreach (var item in result.Data)
            {
                item.ExtractionDateTime =
                    StringHelper.LongDate(item.ExtractionDateTime);

                item.EmailTypeDesc = StringHelper.GetEmailTypeDescription(item.EmailType);
            }

            return Json(new
            {
                draw = request.Draw,
                recordsTotal = result.TotalRecords,
                recordsFiltered = result.FilteredRecords,
                data = result.Data
            });
        }

        [HttpPost]
        public async Task<IActionResult> ViewECert(
    [FromBody] ECertRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefNo) ||
                string.IsNullOrWhiteSpace(request.EmailAddress) ||
                string.IsNullOrWhiteSpace(request.EmailType))
            {
                return BadRequest("Invalid E-Cert request.");
            }

            switch (request.EmailType.ToUpper())
            {
                case "AM":

                    var maturity = await _db.QueryFirstOrDefault<ArchiveEcertMaturityVm>(
                        "Portal_ECert_View",
                        new
                        {
                            GUID = request.Guid,
                            RefNo = request.RefNo,
                            EmailAddress = request.EmailAddress,
                            MaturityDate = request.MaturityDate,
                            EmailType = request.EmailType
                        });

                    if (maturity == null)
                        return NotFound();

                    return PartialView("_ECertMaturityDetails", maturity);


                case "AR" or "AP":

                    var renewal = await _db.QueryFirstOrDefault<ArchiveEcertPlacementRenewalVm>(
                        "Portal_ECert_View",
                        new
                        {
                            GUID = request.Guid,
                            RefNo = request.RefNo,
                            EmailAddress = request.EmailAddress,
                            MaturityDate = request.MaturityDate,
                            EmailType = request.EmailType
                        });

                    if (renewal == null)
                        return NotFound();

                    return PartialView("_ECertPlacementRenewalDetails", renewal);


                default:
                    return BadRequest("Unsupported E-Cert email type.");
            }
        }
    }
}
