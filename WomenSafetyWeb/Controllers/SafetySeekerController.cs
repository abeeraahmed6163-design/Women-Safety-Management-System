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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(
            CreateHelpRequestViewModel model)
        {
            string requestType = model.RequestType?.Trim() ?? string.Empty;
            string[] allowedRequestTypes =
            [
                "Harassment",
                "Being followed",
                "Medical",
                "Unsafe place",
                "Cyber harassment",
                "Other"
            ];

            if (!allowedRequestTypes.Contains(
                requestType,
                StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    nameof(model.RequestType),
                    "Choose a valid emergency type.");
            }

            model.RequestType = requestType;
            model.Location = model.Location?.Trim() ?? string.Empty;
            model.Description = model.Description?.Trim();

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int seekerId))
            {
                return Challenge();
            }

            bool seekerExists = await _context.Users
                .AnyAsync(user => user.UserId == seekerId);
            if (!seekerExists)
                return Challenge();

            var request = new HelpRequest
            {
                SeekerId = seekerId,
                RequestType = model.RequestType,
                Location = model.Location,
                Description = model.Description,
                RequestDate = DateTime.UtcNow,
                Status = HelpRequest.PendingStatus
            };

            _context.HelpRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                requestId = request.RequestId,
                requestType = request.RequestType,
                location = request.Location,
                description = request.Description,
                status = request.Status,
                requestDate = request.RequestDate
            });
        }

        [Authorize]
        [HttpGet]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public async Task<IActionResult> GetRequestStatus(int requestId)
        {
            if (requestId <= 0)
                return BadRequest();

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int seekerId))
            {
                return Challenge();
            }

            var request = await _context.HelpRequests
                .AsNoTracking()
                .Where(item =>
                    item.RequestId == requestId &&
                    item.SeekerId == seekerId)
                .Select(item => new
                {
                    item.RequestId,
                    item.Status,
                    HelperName = item.Helper != null
                        ? item.Helper.FullName
                        : null,
                    LatestUpdate = item.Updates
                        .OrderByDescending(update => update.CreatedAt)
                        .Select(update => update.UpdateText)
                        .FirstOrDefault()
                })
                .SingleOrDefaultAsync();

            return request == null ? NotFound() : Ok(request);
        }

        [Authorize]
        [HttpGet]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public async Task<IActionResult> ReportableUsers()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int reporterId))
            {
                return Challenge();
            }

            var users = await _context.Users
                .AsNoTracking()
                .Where(user => user.UserId != reporterId)
                .OrderBy(user => user.FullName)
                .Select(user => new
                {
                    user.UserId,
                    user.FullName
                })
                .ToListAsync();

            return Ok(users);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateComplaint(
            ComplaintSubmissionViewModel model)
        {
            string[] allowedCategories =
            [
                "Helper behaviour",
                "Helper did not arrive",
                "Delay in response",
                "User conduct",
                "Safety concern",
                "App problem",
                "Other"
            ];

            model.Category = model.Category?.Trim() ?? string.Empty;
            model.Subject = model.Subject?.Trim() ?? string.Empty;
            model.RequestReference = string.IsNullOrWhiteSpace(
                model.RequestReference)
                    ? null
                    : model.RequestReference.Trim();
            model.Description = model.Description?.Trim() ?? string.Empty;

            if (!allowedCategories.Contains(
                model.Category,
                StringComparer.Ordinal))
            {
                ModelState.AddModelError(
                    nameof(model.Category),
                    "Choose a valid complaint type.");
            }

            if (!ModelState.IsValid)
            {
                TempData["ComplaintError"] =
                    "Please complete all required complaint fields.";
                return RedirectToAction(nameof(Complaints));
            }

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int reporterId))
            {
                return Challenge();
            }

            var reportedUser = await _context.Users
                .SingleOrDefaultAsync(user =>
                    user.UserId == model.ReportedUserId);

            if (reportedUser == null || reportedUser.UserId == reporterId)
            {
                TempData["ComplaintError"] =
                    "Choose another valid user to report.";
                return RedirectToAction(nameof(Complaints));
            }

            var report = new Report
            {
                ReporterId = reporterId,
                ReportedUserId = reportedUser.UserId,
                Category = model.Category,
                Subject = model.Subject,
                RequestReference = model.RequestReference,
                Location = string.Empty,
                Description = model.Description,
                ReportDate = DateTime.Now,
                Status = "Pending"
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            TempData["ComplaintSuccess"] =
                $"Complaint #{report.ReportId} was sent to the admin for review.";
            return RedirectToAction(nameof(Complaints));
        }

        public IActionResult Index() => View();
        public IActionResult MyRequests() => View();
        public IActionResult HelperStatus() => View();
        public IActionResult Profile() => View();
        public IActionResult SafetyTips() => View();
        public IActionResult EmergencyContacts() => View();
        public IActionResult RequestHistory() => View();
        public IActionResult EmergencyHelpline() => View();
        public IActionResult Feedback() => View();

        [Authorize]
        public async Task<IActionResult> Complaints()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int reporterId))
            {
                return Challenge();
            }

            var reports = await _context.Reports
                .AsNoTracking()
                .Include(report => report.ReportedUser)
                .Where(report => report.ReporterId == reporterId)
                .OrderByDescending(report => report.ReportDate)
                .ToListAsync();

            return View(reports);
        }
    }
}
