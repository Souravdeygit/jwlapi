using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        // Inject IConfiguration to read appsettings.json
        public ValuesController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ==========================================
        // LOGIN OPERATION (Public)
        // ==========================================

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            var userRecord = await _context.Products
                .FirstOrDefaultAsync(p => p.email == login.Email && p.password == login.Password);

            if (userRecord == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            // Generate the JWT Token
            var token = GenerateJwtToken(userRecord);

            return Ok(new
            {
                message = "Login successful",
                token = token,
                id = userRecord.Id,
                name = userRecord.Name,
                email = userRecord.email
            });
        }

        // Helper method to build the JWT Token
        private string GenerateJwtToken(Product user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Claims store user info inside the token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.email),
                new Claim("Name", user.Name ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2), // Token expires in 2 hours
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ==========================================
        // CRUD OPERATIONS (Protected with [Authorize])
        // ==========================================

        // GET: api/Values (Requires valid JWT Token)
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get()
        {
            return await _context.Products.ToListAsync();
        }

        // GET: api/Values/5 (Requires valid JWT Token)
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> Get(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Record not found." });
            return product;
        }

        // POST: api/Values (Keep AllowAnonymous if this is your Register endpoint)
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<Product>> Post([FromBody] Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }




    }
}
