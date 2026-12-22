using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Model
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string? Designation { get; set; }
        public string? Department { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public DateTime? JoiningDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MonthlySalary { get; set; } = 0;

        public string Status { get; set; } = "Active";
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
        public string? Photo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
