using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedAuthMVC.Data;
using RoleBasedAuthMVC.Models;
using System.Security.Claims;

namespace RoleBasedAuthMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER PAGE
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            model.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);

            model.Role = "User";

            _context.Users.Add(model);

            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(
            string email,
            string password)
        {
            // HARD CODED ADMIN
            if (email == "admin@gmail.com"
                && password == "admin@123")
            {
                var adminClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, email),
                    new Claim(ClaimTypes.Role, "Admin")
                };

                var adminIdentity =
                    new ClaimsIdentity(
                        adminClaims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(adminIdentity));

                return RedirectToAction(
                    "AdminDashboard",
                    "Home");
            }

            // NORMAL USER
            var user = _context.Users
                .FirstOrDefault(x => x.Email == email);

            if (user != null &&
                BCrypt.Net.BCrypt.Verify(
                    password,
                    user.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var identity =
                    new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity));

                return RedirectToAction(
                    "UserDashboard",
                    "Home");
            }

            ViewBag.Message = "Invalid Login";

            return View();
        }

        // LOGOUT
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        // ACCESS DENIED
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}