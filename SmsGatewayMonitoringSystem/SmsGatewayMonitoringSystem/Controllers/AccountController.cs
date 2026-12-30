using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmsGatewayMonitoringSystem.Models;
using SmsGatewayMonitoringSystem.Services;
using System.Security.Claims;

namespace SmsGatewayMonitoringSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly DbService _dbService;

        public AccountController(DbService dbService)
        {
            _dbService = dbService;
        }

        // ========================================
        // LOGIN PAGE
        // ========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View(new LoginVm());
        }

        // ========================================
        // LOGIN POST
        // ========================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginVm model,
            string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // IMPORTANT:
            // Implement this method in DbService.
            // It must verify the user's password securely.
            //var user = await _dbService.ValidateUserAsync(
            //    model.Email,
            //    model.Password
            //);

            var user = new UserVm();

            if (user == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid username or password."
                );

                return View(model);
            }

            // ========================================
            // CREATE USER CLAIMS
            // ========================================

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.GUID.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    user.UserName ?? string.Empty
                ),

                new Claim(
                    ClaimTypes.Email,
                    user.Email ?? string.Empty
                ),

                new Claim(
                    ClaimTypes.Role,
                    user.Role ?? string.Empty
                )
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            // ========================================
            // SIGN IN
            // ========================================

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    //IsPersistent = model.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                }
            );

            // ========================================
            // REDIRECT
            // ========================================

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Dashboard");
        }

        // ========================================
        // LOGOUT
        // ========================================

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login", "Account");
        }

        // ========================================
        // ACCESS DENIED
        // ========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}