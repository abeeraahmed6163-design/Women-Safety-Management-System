
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WomenSafetyWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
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
            return View();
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
    }
}
