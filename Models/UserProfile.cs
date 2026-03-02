namespace EventHub.Models
{
    public class UserProfile
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Student"; // Student, Admin
    }
}
