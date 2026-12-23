using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Staff";

        [Required]
        public string Status { get; set; } = "Active";

        public string Avatar { get; set; } = string.Empty;

        // Stored as JSON in SQLite (e.g. ["Dashboard","Stone Stock"])
        public string PermissionsJson { get; set; } = "[]";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
