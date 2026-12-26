using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WomenSafetyWeb.Models;

[Table("HelpRequests")]
public class HelpRequest
{
    public const string PendingStatus = "Pending";
    public const string AcceptedStatus = "Accepted";
    public const string InProgressStatus = "InProgress";
    public const string CompletedStatus = "Completed";

    [Key]
    public int RequestId { get; set; }

    public int SeekerId { get; set; }

    public int? HelperId { get; set; }

    [Required]
    [MaxLength(100)]
    public string RequestType { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(200)]
    public string? Location { get; set; }

    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = PendingStatus;

    public User? Seeker { get; set; }

    public User? Helper { get; set; }

    public ICollection<RequestUpdate> Updates { get; set; } = new List<RequestUpdate>();

    public Feedback? Feedback { get; set; }
}
