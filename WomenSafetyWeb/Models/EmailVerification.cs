
using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models
{
    public class EmailVerification
    {
        [Key]
        public int VerificationId { get; set; }

        public int UserId { get; set; }

        // OTP or Link
        [Required]
        [MaxLength(10)]
        public string Method { get; set; } = string.Empty;

        // Registration or Login
        [Required]
        [MaxLength(20)]
        public string Purpose { get; set; } = string.Empty;

        // Store hashed values, never the original OTP or token
        public string? OTPHash { get; set; }

        public string? TokenHash { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        // Relationship with User
        public User? User { get; set; }
    }
}
