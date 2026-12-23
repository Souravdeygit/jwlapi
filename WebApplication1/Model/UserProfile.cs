using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string JobTitle { get; set; } = "Administrator";

        public string Department { get; set; } = "Jewellery Management";

        public string Location { get; set; } = "Kolkata, India";

        public string JoiningDate { get; set; } = "2024-01-15";

        public string Role { get; set; } = "Administrator";

        public string EmployeeId { get; set; } = "EMP-001";

        public string Bio { get; set; } = string.Empty;

        // Stores base64 data URL or uploaded file path
        public string? Photo { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
