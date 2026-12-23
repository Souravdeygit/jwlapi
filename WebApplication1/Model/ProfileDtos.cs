using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class ProfileDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JoiningDate { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string? Photo { get; set; }
    }

    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = "Current password is required.")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required.")]
        [MinLength(6, ErrorMessage = "New password must contain at least 6 characters.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
