using Microsoft.AspNetCore.Mvc;

namespace WomenSafetyWeb.Controllers
{
    public class SafetySeekerController : Controller
    {
        public IActionResult Index() => View();              // Dashboard: SOS, Live alert, Helper status, My requests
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
