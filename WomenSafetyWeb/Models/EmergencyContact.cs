
using System.ComponentModel.DataAnnotations;

namespace WomenSafetyWeb.Models
{
    public class EmergencyContact
    {
        [Key]
        public int ContactId { get; set; }

        public int UserId { get; set; }

        public string ContactName { get; set; } = string.Empty;

        public string? Relationship { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public User? User { get; set; }
    }
}

