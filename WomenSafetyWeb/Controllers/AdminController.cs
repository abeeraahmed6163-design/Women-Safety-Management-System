
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WomenSafetyWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WomenSafetyWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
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

        private static List<HelpRequest> requests = new List<HelpRequest>
        {
            new HelpRequest
            {
                RequestId = 1,
                SeekerId = 1,
                Seeker = new User
                {
                    UserId = 1,
                    FullName = "Ayesha Khan",
                    PhoneNumber = "03001234567",
                    Address = "Johar Town, Lahore"
                },
                RequestType = "Travel Assistance",
                Description = "Requesting assistance while travelling.",
                RequestDate = DateTime.UtcNow.AddDays(-8),
                Status = HelpRequest.PendingStatus
            },
            new HelpRequest
            {
                RequestId = 2,
                SeekerId = 2,
                Seeker = new User
                {
                    UserId = 2,
                    FullName = "Sara Ahmed",
                    PhoneNumber = "03111234567",
                    Address = "Gulberg, Lahore"
                },
                RequestType = "Safety Concern",
                Description = "Reporting an unsafe situation near her workplace.",
                RequestDate = DateTime.UtcNow.AddDays(-7),
                Status = HelpRequest.InProgressStatus
            },
            new HelpRequest
            {
                RequestId = 3,
                SeekerId = 3,
                Seeker = new User
                {
                    UserId = 3,
                    FullName = "Zainab Noor",
                    PhoneNumber = "03331234567",
                    Address = "Model Town, Lahore"
                },
                RequestType = "Follow-up Assistance",
                Description = "Request for follow-up assistance.",
                RequestDate = DateTime.UtcNow.AddDays(-6),
                Status = HelpRequest.CompletedStatus
            },
            new HelpRequest
            {
                RequestId = 4,
                SeekerId = 4,
                Seeker = new User
                {
                    UserId = 4,
                    FullName = "Fatima Ali",
                    PhoneNumber = "03221234567",
                    Address = "DHA, Lahore"
                },
                RequestType = "Safety Concern",
                Description = "Reporting a safety concern in her area.",
                RequestDate = DateTime.UtcNow.AddDays(-5),
                Status = HelpRequest.PendingStatus
            }
        };

        private static List<AdminApplicationViewModel> applications =
            new List<AdminApplicationViewModel>
        {
            new AdminApplicationViewModel
            {
                ApplicationId = 1,
                ApplicantName = "Ayesha Khan",
                Email = "ayesha@example.com",
                PhoneNumber = "03001234567",
                AppliedDate = new DateTime(2026, 12, 12),
                Status = "Pending"
            },
            new AdminApplicationViewModel
            {
                ApplicationId = 2,
                ApplicantName = "Sara Ahmed",
                Email = "sara@example.com",
                PhoneNumber = "03111234567",
                AppliedDate = new DateTime(2026, 12, 11),
                Status = "Pending"
            },
            new AdminApplicationViewModel
            {
                ApplicationId = 3,
                ApplicantName = "Fatima Ali",
                Email = "fatima@example.com",
                PhoneNumber = "03221234567",
                AppliedDate = new DateTime(2026, 12, 10),
                Status = "Pending"
            }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Applications()
        {
            return View("~/Views/Admin/Applications.cshtml", applications);
        }

        public IActionResult Users()
        {
            return View(users);
        }

        [HttpGet("/Admin/Requests")]
        public IActionResult Requests()
        {
            return View("~/Views/Admin/Requests.cshtml", requests);
        }

        [HttpGet("/Admin/Reports")]
        public IActionResult Reports()
        {
            return View("~/Views/Admin/Reports.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BlockUser(int userId)
        {
            var user = users.FirstOrDefault(u => u.UserId == userId);

            if (user != null)
                user.IsBlocked = true;

            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UnblockUser(int userId)
        {
            var user = users.FirstOrDefault(u => u.UserId == userId);

            if (user != null)
                user.IsBlocked = false;

            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateRequestStatus(int requestId, string status)
        {
            var request = requests.FirstOrDefault(r => r.RequestId == requestId);

            if (request != null &&
                (status == HelpRequest.PendingStatus ||
                 status == HelpRequest.AcceptedStatus ||
                 status == HelpRequest.InProgressStatus ||
                 status == HelpRequest.CompletedStatus))
            {
                request.Status = status;
            }

            return RedirectToAction("Requests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveApplication(int applicationId)
        {
            var application = applications.FirstOrDefault(
                a => a.ApplicationId == applicationId);

            if (application != null && application.Status == "Pending")
                application.Status = "Approved";

            return RedirectToAction("Applications");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectApplication(int applicationId)
        {
            var application = applications.FirstOrDefault(
                a => a.ApplicationId == applicationId);

            if (application != null && application.Status == "Pending")
                application.Status = "Rejected";

            return RedirectToAction("Applications");
        }
    }
}




