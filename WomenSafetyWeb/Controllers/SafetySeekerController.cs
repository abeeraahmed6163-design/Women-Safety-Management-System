using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenSafetyWeb.Data;
using WomenSafetyWeb.Models;

namespace WomenSafetyWeb.Controllers
{
    public class SafetySeekerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SafetySeekerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        public IActionResult Index() => View();
        public IActionResult MyRequests() => View();
        public IActionResult HelperStatus() => View();
        public IActionResult Profile() => View();
        public IActionResult SafetyTips() => View();
        public IActionResult EmergencyContacts() => View();
        public IActionResult RequestHistory() => View();
        public IActionResult EmergencyHelpline() => View();
        public IActionResult Feedback() => View();
        public IActionResult Complaints() => View();
    }
}
