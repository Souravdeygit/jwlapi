using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Model;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    [Authorize] // Protects all endpoints with your JWT token
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // DTO to accept multipart/form-data (fields + optional photo file)
        public class EmployeeFormDto
        {
            public string EmployeeId { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string? Designation { get; set; }
            public string? Department { get; set; }
            public string? Phone { get; set; }
            public string? Email { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string? Gender { get; set; }
            public DateTime? JoiningDate { get; set; }
            public decimal MonthlySalary { get; set; }
            public string? Status { get; set; }
            public string? EmergencyContact { get; set; }
            public string? Address { get; set; }
            public IFormFile? Photo { get; set; }
        }

        // ==========================================
        // GET ALL + FILTERS + DASHBOARD STATS
        // GET: /api/employees?search=rahul&department=Manufacturing&status=Active
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees(
            [FromQuery] string? search,
            [FromQuery] string? department,
            [FromQuery] string? status)
        {
            var query = _context.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(department) && department != "All Departments")
            {
                query = query.Where(e => e.Department == department);
            }

            if (!string.IsNullOrWhiteSpace(status) && status != "All Status")
            {
                query = query.Where(e => e.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(e =>
                    e.FullName.ToLower().Contains(term) ||
                    e.EmployeeId.ToLower().Contains(term) ||
                    (e.Designation != null && e.Designation.ToLower().Contains(term)) ||
                    (e.Phone != null && e.Phone.ToLower().Contains(term)));
            }

            var employees = await query
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();

            // Summary cards calculated across all employees (matching your JS logic)
            var allEmployees = await _context.Employees.ToListAsync();
            var stats = new
            {
                totalEmployees = allEmployees.Count,
                activeEmployees = allEmployees.Count(e => e.Status == "Active"),
                inactiveEmployees = allEmployees.Count(e => e.Status == "Inactive"),
                totalMonthlySalary = allEmployees.Sum(e => e.MonthlySalary)
            };

            return Ok(new
            {
                success = true,
                count = employees.Count,
                stats,
                data = employees
            });
        }

        // ==========================================
        // GET SINGLE EMPLOYEE
        // GET: /api/employees/5
        // ==========================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            return Ok(new { success = true, data = employee });
        }

        // ==========================================
        // CREATE EMPLOYEE (Supports JSON or FormData + Photo)
        // POST: /api/employees
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromForm] EmployeeFormDto dto)
        {
            var exists = await _context.Employees.AnyAsync(e => e.EmployeeId == dto.EmployeeId);
            if (exists)
            {
                return BadRequest(new
                {
                    success = false,
                    message = $"Employee ID {dto.EmployeeId} already exists"
                });
            }

            string? photoUrl = await SavePhotoAsync(dto.Photo);

            var employee = new Employee
            {
                EmployeeId = dto.EmployeeId,
                FullName = dto.FullName,
                Designation = dto.Designation,
                Department = dto.Department,
                Phone = dto.Phone,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                JoiningDate = dto.JoiningDate,
                MonthlySalary = dto.MonthlySalary,
                Status = string.IsNullOrWhiteSpace(dto.Status) ? "Active" : dto.Status,
                EmergencyContact = dto.EmergencyContact,
                Address = dto.Address,
                Photo = photoUrl,
                CreatedAt = DateTime.UtcNow
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, new
            {
                success = true,
                message = "Employee added successfully",
                data = employee
            });
        }

        // ==========================================
        // UPDATE EMPLOYEE
        // PUT: /api/employees/5
        // ==========================================
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromForm] EmployeeFormDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            employee.EmployeeId = dto.EmployeeId;
            employee.FullName = dto.FullName;
            employee.Designation = dto.Designation;
            employee.Department = dto.Department;
            employee.Phone = dto.Phone;
            employee.Email = dto.Email;
            employee.DateOfBirth = dto.DateOfBirth;
            employee.Gender = dto.Gender;
            employee.JoiningDate = dto.JoiningDate;
            employee.MonthlySalary = dto.MonthlySalary;
            employee.Status = string.IsNullOrWhiteSpace(dto.Status) ? employee.Status : dto.Status;
            employee.EmergencyContact = dto.EmergencyContact;
            employee.Address = dto.Address;

            if (dto.Photo != null)
            {
                employee.Photo = await SavePhotoAsync(dto.Photo);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Employee updated successfully",
                data = employee
            });
        }

        // ==========================================
        // DELETE EMPLOYEE
        // DELETE: /api/employees/5
        // ==========================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return NotFound(new { success = false, message = "Employee not found" });

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Employee deleted successfully"
            });
        }

        // Helper replacing Multer file saving -> wwwroot/uploads
        private async Task<string?> SavePhotoAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(webRoot, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{uniqueName}";
        }
    }
}
