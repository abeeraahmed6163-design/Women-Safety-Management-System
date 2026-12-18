using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenSafetyWeb.Data;
using WomenSafetyWeb.Models;

namespace WomenSafetyWeb.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [Authorize]
    public async Task<IActionResult> Helper()
    {
        if (!TryGetCurrentUserId(out int helperId))
            return Challenge();

        var helper = await _context.Users
            .Where(user => user.UserId == helperId)
            .Select(user => new { user.FullName, user.CreatedAt })
            .SingleOrDefaultAsync();

        if (helper == null)
            return Challenge();

        var ratingQuery = _context.Feedback
            .Where(feedback => feedback.ToUserId == helperId);
        int ratingCount = await ratingQuery.CountAsync();
        double averageRating = ratingCount == 0
            ? 0
            : await ratingQuery.AverageAsync(feedback => (double)feedback.Rating);

        var requests = await _context.HelpRequests
            .Where(request =>
                (request.Status == HelpRequest.PendingStatus &&
                 request.SeekerId != helperId) ||
                request.HelperId == helperId)
            .OrderByDescending(request => request.RequestDate)
            .Select(request => new HelperRequestViewModel
            {
                RequestId = request.RequestId,
                RequestType = request.RequestType,
                Description = request.Description,
                SeekerName = request.Seeker!.FullName,
                RequestDate = request.RequestDate,
                Status = request.Status,
                LatestUpdate = request.Updates
                    .OrderByDescending(update => update.CreatedAt)
                    .Select(update => update.UpdateText)
                    .FirstOrDefault()
            })
            .ToListAsync();

        var model = new HelperDashboardViewModel
        {
            HelperName = helper.FullName,
            MemberSince = helper.CreatedAt,
            CompletedRequests = await _context.HelpRequests.CountAsync(request =>
                request.HelperId == helperId &&
                request.Status == HelpRequest.CompletedStatus),
            AvailableRequestCount = requests.Count(request =>
                request.Status == HelpRequest.PendingStatus),
            RatingCount = ratingCount,
            AverageRating = averageRating,
            Requests = requests
        };

        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AcceptRequest(int requestId)
    {
        if (!TryGetCurrentUserId(out int helperId))
            return Challenge();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        int updated = await _context.HelpRequests
            .Where(request =>
                request.RequestId == requestId &&
                request.Status == HelpRequest.PendingStatus &&
                request.SeekerId != helperId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(request => request.HelperId, helperId)
                .SetProperty(request => request.Status, HelpRequest.AcceptedStatus));

        if (updated == 0)
        {
            await transaction.RollbackAsync();
            var request = await _context.HelpRequests
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.RequestId == requestId);

            if (request == null)
                return NotFound();

            return RedirectWithMessage(
                nameof(Helper),
                request.SeekerId == helperId
                    ? "You cannot accept your own request."
                    : "This request is no longer available. Another Helper may have accepted it.");
        }

        _context.RequestUpdates.Add(new RequestUpdate
        {
            RequestId = requestId,
            HelperId = helperId,
            Status = HelpRequest.AcceptedStatus,
            UpdateText = "Request accepted."
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "You accepted the request.";
        return RedirectToAction(nameof(Helper));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRequestProgress(
        int requestId,
        string? updateText)
    {
        if (!TryGetCurrentUserId(out int helperId))
            return Challenge();

        string update = updateText?.Trim() ?? string.Empty;
        if (update.Length == 0 || update.Length > 500)
        {
            return RedirectWithMessage(
                nameof(Helper),
                "Enter a progress update of up to 500 characters.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        int updated = await _context.HelpRequests
            .Where(item =>
                item.RequestId == requestId &&
                item.HelperId == helperId &&
                (item.Status == HelpRequest.AcceptedStatus ||
                 item.Status == HelpRequest.InProgressStatus))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Status, HelpRequest.InProgressStatus));

        if (updated == 0)
        {
            await transaction.RollbackAsync();
            var request = await _context.HelpRequests
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.RequestId == requestId);

            if (request == null || request.HelperId != helperId)
                return NotFound();

            return RedirectWithMessage(
                nameof(Helper),
                "Progress can only be updated on an accepted, unfinished request.");
        }

        _context.RequestUpdates.Add(new RequestUpdate
        {
            RequestId = requestId,
            HelperId = helperId,
            Status = HelpRequest.InProgressStatus,
            UpdateText = update
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Your progress update was saved.";
        return RedirectToAction(nameof(Helper));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteRequest(int requestId)
    {
        if (!TryGetCurrentUserId(out int helperId))
            return Challenge();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        int updated = await _context.HelpRequests
            .Where(item =>
                item.RequestId == requestId &&
                item.HelperId == helperId &&
                (item.Status == HelpRequest.AcceptedStatus ||
                 item.Status == HelpRequest.InProgressStatus))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Status, HelpRequest.CompletedStatus));

        if (updated == 0)
        {
            await transaction.RollbackAsync();
            var request = await _context.HelpRequests
                .AsNoTracking()
                .SingleOrDefaultAsync(item => item.RequestId == requestId);

            if (request == null || request.HelperId != helperId)
                return NotFound();

            return RedirectWithMessage(
                nameof(Helper),
                "Only an accepted, unfinished request can be completed.");
        }

        _context.RequestUpdates.Add(new RequestUpdate
        {
            RequestId = requestId,
            HelperId = helperId,
            Status = HelpRequest.CompletedStatus,
            UpdateText = "Request marked as completed."
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "The request was marked as completed.";
        return RedirectToAction(nameof(Helper));
    }

    [Authorize]
    public async Task<IActionResult> HelperFeedback()
    {
        if (!TryGetCurrentUserId(out int helperId))
            return Challenge();

        var feedbackQuery = _context.Feedback
            .Where(feedback => feedback.ToUserId == helperId);
        int ratingCount = await feedbackQuery.CountAsync();
        double averageRating = ratingCount == 0
            ? 0
            : await feedbackQuery.AverageAsync(feedback => (double)feedback.Rating);

        var feedback = await feedbackQuery
            .OrderByDescending(item => item.CreatedAt)
            .Select(item => new FeedbackViewModel
            {
                SeekerName = item.FromUser!.FullName,
                RequestType = item.Request != null
                    ? item.Request.RequestType
                    : "Community support",
                Rating = item.Rating,
                Comment = item.Comment,
                CreatedAt = item.CreatedAt
            })
            .Take(50)
            .ToListAsync();

        return View(new HelperFeedbackViewModel
        {
            RatingCount = ratingCount,
            AverageRating = averageRating,
            Feedback = feedback
        });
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
            TempData["ErrorMessage"] = "Choose a rating from 1 to 5 and keep your note under 500 characters.";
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
            return RedirectWithMessage(
                nameof(SeekerRating),
                "Only your completed requests can be rated.");
        }

        bool alreadyRated = await _context.Feedback
            .AnyAsync(feedback => feedback.RequestId == request.RequestId);
        if (alreadyRated)
        {
            return RedirectWithMessage(
                nameof(SeekerRating),
                "This request has already been rated.");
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

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private bool TryGetCurrentUserId(out int userId)
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out userId);
    }

    private IActionResult RedirectWithMessage(string action, string message)
    {
        TempData["ErrorMessage"] = message;
        return RedirectToAction(action);
    }
}
