using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models;

public class Feedback
{
    [Key]
    public int FeedbackId { get; set; }

    public int? RequestId { get; set; }

    public int FromUserId { get; set; }

    public int ToUserId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public HelpRequest? Request { get; set; }

    public User? FromUser { get; set; }

    public User? ToUser { get; set; }
}
