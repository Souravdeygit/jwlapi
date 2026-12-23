using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff";
        public string Status { get; set; } = "Active";
        public string Avatar { get; set; } = string.Empty;
        public List<string> Permissions { get; set; } = [];
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }

    public class CreateUserRequest
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Staff";

        public string? Status { get; set; }

        public string? Avatar { get; set; }

        public List<string>? Permissions { get; set; }
    }

    public class UpdateUserRequest
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Address { get; set; }

        // Optional on update: only re-hashed if a new password is provided
        public string? Password { get; set; }

        [Required]
        public string Role { get; set; } = "Staff";

        public string? Status { get; set; }

        public string? Avatar { get; set; }

        public List<string>? Permissions { get; set; }
    }
}
