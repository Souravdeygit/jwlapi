using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Authorize]
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<AppUser> _passwordHasher = new();

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .ToListAsync();

            var dtos = users.Select(ToDto).ToList();

            return Ok(new
            {
                success = true,
                count = dtos.Count,
                data = dtos
            });
        }

        // POST: /api/users
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user data.",
                    errors = ModelState
                });
            }

            var normalizedEmail = request.Email.Trim().ToLower();
            var exists = await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);
            if (exists)
            {
                return Conflict(new
                {
                    success = false,
                    message = "A user with this email already exists."
                });
            }

            var trimmedName = request.Name.Trim();
            var user = new AppUser
            {
                Name = trimmedName,
                Email = request.Email.Trim(),
                Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
                Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim(),
                Role = string.IsNullOrWhiteSpace(request.Role) ? "Staff" : request.Role.Trim(),
                Status = request.Status == "Inactive" ? "Inactive" : "Active",
                Avatar = !string.IsNullOrWhiteSpace(request.Avatar)
                    ? request.Avatar.Trim()
                    : trimmedName[..1].ToUpper(),
                PermissionsJson = JsonSerializer.Serialize(request.Permissions ?? []),
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "User created successfully.",
                data = ToDto(user)
            });
        }

        // PUT: /api/users/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user data.",
                    errors = ModelState
                });
            }

            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { success = false, message = "User not found." });
            }

            var normalizedEmail = request.Email.Trim().ToLower();
            var emailTaken = await _context.Users
                .AnyAsync(u => u.Id != id && u.Email.ToLower() == normalizedEmail);
            if (emailTaken)
            {
                return Conflict(new { success = false, message = "Email is already used by another user." });
            }

            var trimmedName = request.Name.Trim();
            user.Name = trimmedName;
            user.Email = request.Email.Trim();
            user.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
            user.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
            user.Role = string.IsNullOrWhiteSpace(request.Role) ? user.Role : request.Role.Trim();
            user.Status = request.Status == "Inactive" ? "Inactive" : "Active";

            if (!string.IsNullOrWhiteSpace(request.Avatar))
            {
                user.Avatar = request.Avatar.Trim();
            }

            if (request.Permissions != null)
            {
                user.PermissionsJson = JsonSerializer.Serialize(request.Permissions);
            }

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "User updated successfully."
            });
        }

        // DELETE: /api/users/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { success = false, message = "User not found." });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "User deleted successfully."
            });
        }

        private static UserDto ToDto(AppUser u)
        {
            List<string> permissions;
            try
            {
                permissions = JsonSerializer.Deserialize<List<string>>(u.PermissionsJson) ?? [];
            }
            catch
            {
                permissions = [];
            }

            return new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                Status = u.Status,
                Avatar = u.Avatar,
                Permissions = permissions,
                Phone = u.Phone,
                Address = u.Address
            };
        }
    }
}

