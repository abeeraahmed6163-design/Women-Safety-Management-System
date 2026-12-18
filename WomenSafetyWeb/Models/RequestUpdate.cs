using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models;

public class RequestUpdate
{
    [Key]
    public int RequestUpdateId { get; set; }

    public int RequestId { get; set; }

    public int HelperId { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string UpdateText { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public HelpRequest? Request { get; set; }

    public User? Helper { get; set; }
}
