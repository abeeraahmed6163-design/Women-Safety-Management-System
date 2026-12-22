
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WomenSafetyWeb.Models;

[Table("HelperApplications")]
public class HelperApplication
{
    [Key]
    public int ApplicationId { get; set; }

    public int UserId { get; set; }

    public DateTime AppliedDate { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    [MaxLength(500)]
    public string? AdminRemarks { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public User? User { get; set; }
}