
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WomenSafetyWeb.Models;

namespace WomenSafetyWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        // Temporary user data until database integration
        private static List<AdminUserViewModel> users = new List<AdminUserViewModel>
        {
            new AdminUserViewModel
            {
                UserId = 1,
                FullName = "Ayesha Khan",
                Email = "ayesha@example.com",
                PhoneNumber = "03001234567",
                IsBlocked = false
            },

            new AdminUserViewModel
            {
                UserId = 2,
                FullName = "Sara Ahmed",
                Email = "sara@example.com",
                PhoneNumber = "03111234567",
                IsBlocked = false
            },

            new AdminUserViewModel
            {
                UserId = 3,
                FullName = "Fatima Ali",
                Email = "fatima@example.com",
                PhoneNumber = "03221234567",
                IsBlocked = true
            },

            new AdminUserViewModel
            {
                UserId = 4,
                FullName = "Zainab Noor",
                Email = "zainab@example.com",
                PhoneNumber = "03331234567",
                IsBlocked = false
            }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult SafetyTips()
        {
            return View();
        }

        public IActionResult Applications()
        {
            return View();
        }

        public IActionResult Users()
        {
            return View(users);
        }

        [HttpGet("/Admin/Requests")]
        public IActionResult Requests()
        {
            return View("~/Views/Admin/Requests.cshtml");
        }

        [HttpGet("/Admin/Reports")]
        public IActionResult Reports()
        {
            return View("~/Views/Admin/Reports.cshtml");
        }

        // Block a user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BlockUser(int userId)
        {
            var user = users.FirstOrDefault(u => u.UserId == userId);

            if (user != null)
            {
                user.IsBlocked = true;
            }

            return RedirectToAction("Users");
        }

        // Unblock a user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UnblockUser(int userId)
        {
            var user = users.FirstOrDefault(u => u.UserId == userId);

            if (user != null)
            {
                user.IsBlocked = false;
            }

            return RedirectToAction("Users");
        }
    }
}

