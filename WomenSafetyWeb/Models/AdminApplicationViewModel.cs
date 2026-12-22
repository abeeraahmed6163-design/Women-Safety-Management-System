
namespace WomenSafetyWeb.Models
{
    public class AdminApplicationViewModel
    {
        public int ApplicationId { get; set; }

        public string ApplicantName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime AppliedDate { get; set; }

        public string Status { get; set; } = "Pending";
    }
}
