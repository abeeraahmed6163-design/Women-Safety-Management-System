using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WomenSafetyWeb.Models;

[Table("Reports")]
public class Report
{
    [Key]
    public int ReportId { get; set; }

    public int ReporterId { get; set; }

    public int? ReportedUserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(80)]
    public string? Subject { get; set; }

    [MaxLength(50)]
    public string? RequestReference { get; set; }

    [Required]
    [MaxLength(250)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime ReportDate { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Pending";

    [MaxLength(500)]
    public string? AdminRemarks { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public User? Reporter { get; set; }

    public User? ReportedUser { get; set; }
}
