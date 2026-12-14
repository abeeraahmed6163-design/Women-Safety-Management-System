
using Microsoft.AspNetCore.Mvc;

namespace WomenSafetyWeb.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult ChooseRole()
        {
            return View();
        }
    }
}
