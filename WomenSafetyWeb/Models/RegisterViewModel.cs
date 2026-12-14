
using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models
{
    public class RegisterViewModel
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [Required]
        [MinLength(8)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string EmergencyContact1Name { get; set; } = string.Empty;

        public string? EmergencyContact1Relationship { get; set; }

        [Required]
        [Phone]
        public string EmergencyContact1Phone { get; set; } = string.Empty;

        public string? EmergencyContact2Name { get; set; }

        public string? EmergencyContact2Relationship { get; set; }

        public string? EmergencyContact2Phone { get; set; }

        [Required]
[RegularExpression("^(OTP|Link)$",
    ErrorMessage = "Please select a valid verification method.")]
public string VerificationMethod { get; set; } = "OTP";
    }
    
}