using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models;

public class CreateHelpRequestViewModel
{
    [Required]
    [StringLength(100)]
    public string RequestType { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}

public class HelperDashboardViewModel
{
    public string HelperName { get; set; } = string.Empty;

    public DateTime MemberSince { get; set; }

    public int CompletedRequests { get; set; }

    public int AvailableRequestCount { get; set; }

    public int RatingCount { get; set; }

    public double AverageRating { get; set; }

    public List<HelperRequestViewModel> Requests { get; set; } = [];
}

public class HelperRequestViewModel
{
    public int RequestId { get; set; }

    public string RequestType { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Location { get; set; }

    public string SeekerName { get; set; } = string.Empty;

    public DateTime RequestDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? LatestUpdate { get; set; }
}

public class HelperFeedbackViewModel
{
    public int RatingCount { get; set; }

    public double AverageRating { get; set; }

    public List<FeedbackViewModel> Feedback { get; set; } = [];
}

public class FeedbackViewModel
{
    public string SeekerName { get; set; } = string.Empty;

    public string RequestType { get; set; } = string.Empty;

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class SeekerRatingViewModel
{
    public List<RateableRequestViewModel> Requests { get; set; } = [];
}

public class RateableRequestViewModel
{
    public int RequestId { get; set; }

    public string RequestType { get; set; } = string.Empty;

    public string HelperName { get; set; } = string.Empty;

    public DateTime? CompletedAt { get; set; }
}

public class SubmitFeedbackViewModel
{
    [Required]
    public int RequestId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }
}
