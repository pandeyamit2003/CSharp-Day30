using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RoleBasedAuthMVC.Controllers
{
    public class HomeController : Controller
    {
        [Authorize(Roles = "User")]
        public IActionResult UserDashboard()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminDashboard()
        {
            return View();
        }
    }
}