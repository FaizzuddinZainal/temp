using SmsGatewayMonitoringSystem.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// ========================================
// MVC SERVICES
// ========================================

builder.Services.AddControllersWithViews();

// ========================================
// DATABASE SERVICES
// ========================================

builder.Services.AddScoped<DbService>();

// ========================================
// COOKIE AUTHENTICATION
// ========================================

//builder.Services
//    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.LoginPath = "/Account/Login";
//        options.LogoutPath = "/Account/Logout";
//        options.AccessDeniedPath = "/Account/AccessDenied";

//        options.ExpireTimeSpan = TimeSpan.FromHours(8);
//        options.SlidingExpiration = true;

//        options.Cookie.Name = "RelayOps.Auth";
//        options.Cookie.HttpOnly = true;
//        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
//        options.Cookie.SameSite = SameSiteMode.Lax;
//    });

// ========================================
// AUTHORIZATION
// ========================================

builder.Services.AddAuthorization();

// ========================================
// BUILD APPLICATION
// ========================================

var app = builder.Build();

// ========================================
// ERROR HANDLING
// ========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// ========================================
// MIDDLEWARE
// ========================================

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Authentication MUST run before Authorization
app.UseAuthentication();
app.UseAuthorization();

// ========================================
// ROUTING
// ========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();