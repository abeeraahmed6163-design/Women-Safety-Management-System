
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenSafetyWeb.Data;
using WomenSafetyWeb.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace WomenSafetyWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ADMIN DASHBOARD
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();

            ViewBag.TotalRequests =
                await _context.HelpRequests.CountAsync();

            ViewBag.PendingApplications =
                await _context.HelperApplications.CountAsync(
                    a => a.Status == "Pending");

            ViewBag.TotalReports =
                await _context.Reports.CountAsync();

            ViewBag.PendingReports =
                await _context.Reports.CountAsync(
                    report => report.Status == "Pending");

            return View();
        }

        [HttpGet("/Admin/PendingReportCount")]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public async Task<IActionResult> PendingReportCount()
        {
            int pendingReports = await _context.Reports.CountAsync(
                report => report.Status == "Pending");

            return Json(new { pendingReports });
        }

        // HELPER APPLICATIONS
        public async Task<IActionResult> Applications()
        {
            var applications = await _context.HelperApplications
                .Include(a => a.User)
                .OrderByDescending(a => a.AppliedDate)
                .Select(a => new AdminApplicationViewModel
                {
                    ApplicationId = a.ApplicationId,
                    ApplicantName = a.User != null
                        ? a.User.FullName : "Unknown",
                    Email = a.User != null
                        ? a.User.Email : "",
                    PhoneNumber = a.User != null
                        ? a.User.PhoneNumber : "",
                    AppliedDate = a.AppliedDate,
                    Status = a.Status
                })
                .ToListAsync();

            return View("~/Views/Admin/Applications.cshtml",
                applications);
        }

        // USERS
        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .OrderBy(u => u.FullName)
                .Select(u => new AdminUserViewModel
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    IsBlocked = u.IsBlocked
                })
                .ToListAsync();

            return View(users);
        }

        // HELP REQUESTS
        [HttpGet("/Admin/Requests")]
        public async Task<IActionResult> Requests()
        {
            var requests = await _context.HelpRequests
                .Include(r => r.Seeker)
                .Include(r => r.Helper)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View("~/Views/Admin/Requests.cshtml",
                requests);
        }

        // REPORTS
        [HttpGet("/Admin/Reports")]
        public async Task<IActionResult> Reports()
        {
            var reports = await _context.Reports
                .Include(r => r.Reporter)
                .Include(r => r.ReportedUser)
                .OrderByDescending(r => r.ReportDate)
                .ToListAsync();

            return View("~/Views/Admin/Reports.cshtml",
                reports);
        }

        // BLOCK USER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user != null)
            {
                user.IsBlocked = true;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Users));
        }

        // UNBLOCK USER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnblockUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user != null)
            {
                user.IsBlocked = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Users));
        }

        // UPDATE HELP REQUEST STATUS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRequestStatus(
            int requestId, string status)
        {
            var validStatuses = new[]
            {
                HelpRequest.PendingStatus,
                HelpRequest.AcceptedStatus,
                HelpRequest.InProgressStatus,
                HelpRequest.CompletedStatus
            };

            if (validStatuses.Contains(status))
            {
                var request =
                    await _context.HelpRequests.FindAsync(requestId);

                if (request != null)
                {
                    request.Status = status;
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Requests));
        }

        // APPROVE HELPER APPLICATION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveApplication(
            int applicationId)
        {
            var application = await _context.HelperApplications
                .Include(a => a.User)
                .FirstOrDefaultAsync(
                    a => a.ApplicationId == applicationId);

            if (application != null &&
                application.Status == "Pending")
            {
                application.Status = "Approved";
                application.ReviewedAt = DateTime.Now;

                if (application.User != null)
                {
                    application.User.Role = "Helper";
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Applications));
        }

        // REJECT HELPER APPLICATION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectApplication(
            int applicationId)
        {
            var application =
                await _context.HelperApplications
                    .FirstOrDefaultAsync(
                        a => a.ApplicationId == applicationId);

            if (application != null &&
                application.Status == "Pending")
            {
                application.Status = "Rejected";
                application.ReviewedAt = DateTime.Now;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Applications));
        }

        // UPDATE REPORT STATUS
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReportStatus(
            int reportId, string status)
        {
            var validStatuses = new[]
            {
                "Pending",
                "Under Review",
                "Resolved"
            };

            if (!validStatuses.Contains(status))
            {
                return RedirectToAction(nameof(Reports));
            }

            var report = await _context.Reports.FindAsync(reportId);

            if (report != null)
            {
                report.Status = status;
                report.ReviewedAt = DateTime.Now;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Reports));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveReport(
            int reportId,
            string decision)
        {
            var report = await _context.Reports
                .Include(item => item.Reporter)
                .Include(item => item.ReportedUser)
                .FirstOrDefaultAsync(item => item.ReportId == reportId);

            if (report == null)
                return NotFound();

            switch (decision)
            {
                case "KeepBoth":
                    if (report.Reporter != null)
                        report.Reporter.IsBlocked = false;
                    if (report.ReportedUser != null)
                        report.ReportedUser.IsBlocked = false;
                    report.AdminRemarks = "Both users kept active.";
                    break;

                case "BlockReporter":
                    if (report.Reporter == null)
                        return NotFound();
                    report.Reporter.IsBlocked = true;
                    report.AdminRemarks = "The reporting user was blocked.";
                    break;

                case "BlockReportedUser":
                    if (report.ReportedUser == null)
                        return BadRequest();
                    report.ReportedUser.IsBlocked = true;
                    report.AdminRemarks = "The reported user was blocked.";
                    break;

                default:
                    return BadRequest();
            }

            report.Status = "Resolved";
            report.ReviewedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Reports));
        }
    }
}
