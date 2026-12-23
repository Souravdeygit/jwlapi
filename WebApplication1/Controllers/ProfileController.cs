using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Authorize]
    [Route("api/profile")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<AppUser> _passwordHasher = new();

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/profile
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var (userId, emailClaim, nameClaim) = GetCurrentUserClaims();
            if (userId == 0 && string.IsNullOrEmpty(emailClaim))
            {
                return Unauthorized(new { success = false, message = "Invalid user token." });
            }

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => (userId > 0 && p.UserId == userId) ||
                                          (!string.IsNullOrEmpty(emailClaim) && p.Email.ToLower() == emailClaim.ToLower()));

            // Auto-initialize a default profile row for first-time logins
            if (profile == null)
            {
                var parts = (nameClaim ?? "Admin User").Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var firstName = parts.Length > 0 ? parts[0] : "Admin";
                var lastName = parts.Length > 1 ? parts[1] : "";

                profile = new UserProfile
                {
                    UserId = userId,
                    FirstName = firstName,
                    LastName = lastName,
                    Email = emailClaim ?? string.Empty,
                    Phone = "+91 98765 43210",
                    JobTitle = "Administrator",
                    Department = "Jewellery Management",
                    Location = "Kolkata, India",
                    JoiningDate = "2024-01-15",
                    Role = "Administrator",
                    EmployeeId = userId > 0 ? $"EMP-{userId:D3}" : "EMP-001",
                    Bio = "Managing jewellery operations, employees, stone inventory and business reports."
                };

                _context.UserProfiles.Add(profile);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                success = true,
                data = ToDto(profile)
            });
        }

        // PUT: /api/profile
        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] ProfileDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid profile data." });
            }

            var (userId, emailClaim, _) = GetCurrentUserClaims();
            if (userId == 0 && string.IsNullOrEmpty(emailClaim))
            {
                return Unauthorized(new { success = false, message = "Invalid user token." });
            }

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => (userId > 0 && p.UserId == userId) ||
                                          (!string.IsNullOrEmpty(emailClaim) && p.Email.ToLower() == emailClaim.ToLower()));

            if (profile == null)
            {
                profile = new UserProfile { UserId = userId };
                _context.UserProfiles.Add(profile);
            }

            profile.FirstName = request.FirstName.Trim();
            profile.LastName = request.LastName.Trim();
            profile.Email = request.Email.Trim();
            profile.Phone = request.Phone.Trim();
            profile.JobTitle = request.JobTitle.Trim();
            profile.Department = request.Department.Trim();
            profile.Location = request.Location.Trim();
            profile.JoiningDate = request.JoiningDate.Trim();
            profile.Role = request.Role.Trim();
            profile.EmployeeId = string.IsNullOrWhiteSpace(request.EmployeeId) ? profile.EmployeeId : request.EmployeeId.Trim();
            profile.Bio = request.Bio.Trim();
            profile.Photo = request.Photo;
            profile.UpdatedAt = DateTime.UtcNow;

            // Keep display name/email synced on login account if present
            if (userId > 0)
            {
                var productUser = await _context.Products.FindAsync(userId);
                if (productUser != null)
                {
                    productUser.Name = $"{profile.FirstName} {profile.LastName}".Trim();
                    if (!string.IsNullOrWhiteSpace(profile.Email))
                    {
                        productUser.email = profile.Email;
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Profile updated successfully."
            });
        }

        // POST: /api/profile/change-password
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid password input." });
            }

            var (userId, emailClaim, _) = GetCurrentUserClaims();
            if (userId == 0 && string.IsNullOrEmpty(emailClaim))
            {
                return Unauthorized(new { success = false, message = "Invalid user token." });
            }

            bool passwordUpdated = false;

            // 1. Check & update primary login record in Products table
            var productUser = userId > 0
                ? await _context.Products.FindAsync(userId)
                : await _context.Products.FirstOrDefaultAsync(p => p.email.ToLower() == emailClaim!.ToLower());

            if (productUser != null)
            {
                if (productUser.password != request.CurrentPassword)
                {
                    return BadRequest(new { success = false, message = "Current password is incorrect." });
                }

                productUser.password = request.NewPassword;
                passwordUpdated = true;
            }

            // 2. Also check & update AppUsers table if user exists there
            var appUser = !string.IsNullOrEmpty(emailClaim)
                ? await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == emailClaim.ToLower())
                : null;

            if (appUser != null)
            {
                if (!passwordUpdated)
                {
                    var verifyResult = _passwordHasher.VerifyHashedPassword(appUser, appUser.PasswordHash, request.CurrentPassword);
                    if (verifyResult == PasswordVerificationResult.Failed)
                    {
                        return BadRequest(new { success = false, message = "Current password is incorrect." });
                    }
                }

                appUser.PasswordHash = _passwordHasher.HashPassword(appUser, request.NewPassword);
                passwordUpdated = true;
            }

            if (!passwordUpdated)
            {
                return NotFound(new { success = false, message = "User account not found." });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Password updated successfully."
            });
        }

        private (int userId, string? email, string? name) GetCurrentUserClaims()
        {
            var idValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            int.TryParse(idValue, out var userId);

            var email = User.FindFirstValue(ClaimTypes.Email)
                        ?? User.FindFirstValue(JwtRegisteredClaimNames.Email);

            var name = User.FindFirstValue("Name")
                       ?? User.FindFirstValue(ClaimTypes.Name);

            return (userId, email, name);
        }

        private static ProfileDto ToDto(UserProfile p) => new()
        {
            FirstName = p.FirstName,
            LastName = p.LastName,
            Email = p.Email,
            Phone = p.Phone,
            JobTitle = p.JobTitle,
            Department = p.Department,
            Location = p.Location,
            JoiningDate = p.JoiningDate,
            Role = p.Role,
            EmployeeId = p.EmployeeId,
            Bio = p.Bio,
            Photo = p.Photo
        };
    }
}
