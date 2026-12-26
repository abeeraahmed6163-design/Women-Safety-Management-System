using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models;

public class ComplaintSubmissionViewModel
{
    [Range(1, int.MaxValue)]
    public int ReportedUserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Subject { get; set; } = string.Empty;

    [StringLength(50)]
    public string? RequestReference { get; set; }

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
}
