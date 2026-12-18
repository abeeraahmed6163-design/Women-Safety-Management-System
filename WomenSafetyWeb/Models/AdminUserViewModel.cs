namespace WomenSafetyWeb.Models
{
    public class AdminUserViewModel
    {
        public int UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsBlocked { get; set; }
    }
}