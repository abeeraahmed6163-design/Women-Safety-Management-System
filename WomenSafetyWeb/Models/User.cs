
namespace WomenSafetyWeb.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        // User account role: Helper or Seeker
        public string Role { get; set; } = string.Empty;

        // Email ownership verification during registration
        public bool IsEmailVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        public ICollection<EmergencyContact> EmergencyContacts { get; set; }
            = new List<EmergencyContact>();

        public ICollection<HelpRequest> RequestsAsSeeker { get; set; }
            = new List<HelpRequest>();

        public ICollection<HelpRequest> RequestsAsHelper { get; set; }
            = new List<HelpRequest>();

        public ICollection<RequestUpdate> RequestUpdates { get; set; }
            = new List<RequestUpdate>();

        public ICollection<Feedback> FeedbackGiven { get; set; }
            = new List<Feedback>();

        public ICollection<Feedback> FeedbackReceived { get; set; }
            = new List<Feedback>();
    }
}

