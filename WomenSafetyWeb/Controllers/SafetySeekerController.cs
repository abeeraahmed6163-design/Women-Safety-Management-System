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

        public IActionResult Index() => View();              // Dashboard: SOS, Live alert, Helper status, My requests
        public IActionResult MyRequests() => View();
        public IActionResult HelperStatus() => View();
        public IActionResult Profile() => View();
        public IActionResult SafetyTips() => View();
        public IActionResult EmergencyContacts() => View();
        public IActionResult RequestHistory() => View();
        public IActionResult EmergencyHelpline() => View();

        [Authorize]
        public IActionResult Feedback()
        {
            return RedirectToAction(nameof(SeekerRating));
        }

        [Authorize]
        public async Task<IActionResult> SeekerRating()
        {
            if (!TryGetCurrentUserId(out int seekerId))
                return Challenge();

            var model = new SeekerRatingViewModel
            {
                Requests = await _context.HelpRequests
                    .Where(request =>
                        request.SeekerId == seekerId &&
                        request.HelperId != null &&
                        request.HelperId != seekerId &&
                        request.Status == HelpRequest.CompletedStatus &&
                        !_context.Feedback.Any(feedback =>
                            feedback.RequestId == request.RequestId))
                    .OrderByDescending(request => request.RequestDate)
                    .Select(request => new RateableRequestViewModel
                    {
                        RequestId = request.RequestId,
                        RequestType = request.RequestType,
                        HelperName = request.Helper!.FullName,
                        CompletedAt = request.Updates
                            .Where(update => update.Status == HelpRequest.CompletedStatus)
                            .OrderByDescending(update => update.CreatedAt)
                            .Select(update => (DateTime?)update.CreatedAt)
                            .FirstOrDefault()
                    })
                    .ToListAsync()
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitRating(SubmitFeedbackViewModel model)
        {
            if (!TryGetCurrentUserId(out int seekerId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] =
                    "Choose a rating from 1 to 5 and keep your note under 500 characters.";
                return RedirectToAction(nameof(SeekerRating));
            }

            var request = await _context.HelpRequests
                .AsNoTracking()
                .SingleOrDefaultAsync(item =>
                    item.RequestId == model.RequestId &&
                    item.SeekerId == seekerId &&
                    item.HelperId != null &&
                    item.HelperId != seekerId &&
                    item.Status == HelpRequest.CompletedStatus);

            if (request == null)
            {
                TempData["ErrorMessage"] =
                    "Only your completed requests can be rated.";
                return RedirectToAction(nameof(SeekerRating));
            }

            bool alreadyRated = await _context.Feedback
                .AnyAsync(feedback => feedback.RequestId == request.RequestId);
            if (alreadyRated)
            {
                TempData["ErrorMessage"] =
                    "This request has already been rated.";
                return RedirectToAction(nameof(SeekerRating));
            }

            _context.Feedback.Add(new Feedback
            {
                RequestId = request.RequestId,
                FromUserId = seekerId,
                ToUserId = request.HelperId!.Value,
                Rating = model.Rating,
                Comment = string.IsNullOrWhiteSpace(model.Comment)
                    ? null
                    : model.Comment.Trim()
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Thank you. Your rating was saved.";
            return RedirectToAction(nameof(SeekerRating));
        }

        private bool TryGetCurrentUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }
    }
}
