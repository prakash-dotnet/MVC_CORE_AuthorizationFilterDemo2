using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MVC_CORE_AuthorizationFilterDemo2.Controllers
{
    public class LoginController : Controller
    {
        
            // GET: /Login/Login
            [HttpGet]
            public IActionResult Login()
            {
                return View();
            }

            // POST: /Login/Login
            [HttpPost]
            public async Task<IActionResult> Login(string userName, string password)
            {
                if (userName == "prakash" && password == "india")
                {
                    // ✅ Create user claims
                    var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, userName)
                };

                    // Create identity and principal
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    // Sign in
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    // Redirect to secure page
                    return RedirectToAction("SecureMethod");
                }

                ViewBag.Message = "Invalid Username or Password!";
                return View();
            }

            // ✅ Accessible only if logged in
            [Authorize]
            public IActionResult SecureMethod()
            {
                return Content($"Welcome, {User.Identity?.Name}! You are accessing a secure method.");
            }

            // 🚪 Publicly accessible method
            [AllowAnonymous]
            public IActionResult NonSecureMethod()
            {
                return Content("This is a Non-Secure method. Anyone can access this.");
            }

            // Logout
            [Authorize]
            public async Task<IActionResult> Logout()
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login");
            }

            public IActionResult AccessDenied()
            {
                return Content("Access Denied! You do not have permission to view this page.");
            }
        }
   
}
