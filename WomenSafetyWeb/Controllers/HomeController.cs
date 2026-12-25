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

    public IActionResult Contact()
    {
        return View();
    }

    [Authorize]
    public IActionResult Helper()
    {
        return RedirectToAction("Index", "CommunityHelper");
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
            UpdateText = "Request accepted.",
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "You accepted the request.";
        return RedirectToAction("Index", "CommunityHelper");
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
            UpdateText = update,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "Your progress update was saved.";
        return RedirectToAction("Index", "CommunityHelper");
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
            UpdateText = "Request marked as completed.",
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["SuccessMessage"] = "The request was marked as completed.";
        return RedirectToAction("Index", "CommunityHelper");
    }

    [Authorize]
    public IActionResult HelperFeedback()
    {
        return RedirectToAction("Feedback", "CommunityHelper");
    }

    [Authorize]
    public IActionResult SeekerRating()
    {
        return RedirectToAction("SeekerRating", "SafetySeeker");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SubmitRating(SubmitFeedbackViewModel model)
    {
        return RedirectToAction("SeekerRating", "SafetySeeker");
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
