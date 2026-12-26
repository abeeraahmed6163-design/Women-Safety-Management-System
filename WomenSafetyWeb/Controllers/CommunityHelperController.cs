using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenSafetyWeb.Data;
using WomenSafetyWeb.Models;

namespace WomenSafetyWeb.Controllers;

public class CommunityHelperController : Controller
{
    private readonly ApplicationDbContext _context;

    public CommunityHelperController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Index()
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
                Location = request.Location,
                SeekerName = request.Seeker!.FullName,
                RequestDate = request.RequestDate,
                Status = request.Status,
                LatestUpdate = request.Updates
                    .OrderByDescending(update => update.CreatedAt)
                    .Select(update => update.UpdateText)
                    .FirstOrDefault()
            })
            .ToListAsync();

        return View(new HelperDashboardViewModel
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
        });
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

            TempData["ErrorMessage"] = request.SeekerId == helperId
                ? "You cannot accept your own request."
                : "This request is no longer available. Another Helper may have accepted it.";
            return RedirectToAction(nameof(Index));
        }

        _context.RequestUpdates.Add(new RequestUpdate
        {
            RequestId = requestId,
            HelperId = helperId,
            Status = HelpRequest.AcceptedStatus,
            UpdateText = "Request accepted.",
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "You accepted the request.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRequestProgress(int requestId, string? updateText)
    {
        if (!TryGetCurrentUserId(out int helperId))
            return Challenge();

        string update = updateText?.Trim() ?? string.Empty;
        if (update.Length == 0 || update.Length > 500)
        {
            TempData["ErrorMessage"] = "Enter a progress update of up to 500 characters.";
            return RedirectToAction(nameof(Index));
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
            TempData["ErrorMessage"] =
                "Progress can only be updated on an accepted, unfinished request.";
            return RedirectToAction(nameof(Index));
        }

        _context.RequestUpdates.Add(new RequestUpdate
        {
            RequestId = requestId,
            HelperId = helperId,
            Status = HelpRequest.InProgressStatus,
            UpdateText = update,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "Your progress update was saved.";
        return RedirectToAction(nameof(Index));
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
            TempData["ErrorMessage"] =
                "Only an accepted, unfinished request can be completed.";
            return RedirectToAction(nameof(Index));
        }

        _context.RequestUpdates.Add(new RequestUpdate
        {
            RequestId = requestId,
            HelperId = helperId,
            Status = HelpRequest.CompletedStatus,
            UpdateText = "Request marked as completed.",
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "The request was marked as completed.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Feedback()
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

    private bool TryGetCurrentUserId(out int userId)
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out userId);
    }
}
