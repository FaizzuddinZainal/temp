using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;
using System.Data;
using System.Diagnostics;
using System.Net.NetworkInformation;

namespace SmsGatewayMonitoringSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly DbService _db;

        public UserController(DbService db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(
            string? username,
            string? email,
            int pageNumber = 1,
            int pageSize = 25)
        {
            var result = await _db.QueryPaged<UserVm>(
            "Portal_User_Search",
            new
            {
                PageNumber = pageNumber,
                PageSize = pageSize
            });

            ViewBag.PageNumber = pageNumber;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = result.TotalRecords;
            ViewBag.TotalPages = (int)Math.Ceiling(
                (double)result.TotalRecords / pageSize);

            return View(result.Data);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorVm { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    //[Authorize(Roles = "Administrator")]
    //public class UserMaintenanceController : Controller
    //{
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }
    //}
}
