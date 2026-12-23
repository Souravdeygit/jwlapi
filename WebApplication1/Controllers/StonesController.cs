using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Authorize]
    [Route("api/stones")]
    [ApiController]
    public class StonesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StonesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/stones?search=&stoneType=&category=
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] string? stoneType,
            [FromQuery] string? category)
        {
            var query = _context.Stones.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    s.StoneName.ToLower().Contains(term) ||
                    s.StoneType.ToLower().Contains(term) ||
                    s.StoneCategory.ToLower().Contains(term) ||
                    s.StoneSize.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(stoneType))
            {
                var typeFilter = stoneType.Trim().ToLower();
                query = query.Where(s => s.StoneType.ToLower() == typeFilter);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var categoryFilter = category.Trim().ToLower();
                query = query.Where(s => s.StoneCategory.ToLower() == categoryFilter);
            }

            var stones = await query
                .OrderByDescending(s => s.Id)
                .Select(s => ToDto(s))
                .ToListAsync();

            return Ok(new
            {
                success = true,
                count = stones.Count,
                data = stones
            });
        }

        // GET: /api/stones/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var stone = await _context.Stones.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (stone == null)
            {
                return NotFound(new { success = false, message = "Stone not found." });
            }

            return Ok(new
            {
                success = true,
                data = ToDto(stone)
            });
        }

        // POST: /api/stones
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StoneUpsertRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid stone data.", errors = ModelState });
            }

            var stone = new Stone
            {
                StoneType = request.StoneType.Trim(),
                StoneName = request.StoneName.Trim(),
                StoneSize = request.StoneSize.Trim(),
                StoneCategory = request.StoneCategory.Trim(),
                Count = request.Count!.Value,
                Price = request.Price!.Value,
                CreatedAt = DateTime.UtcNow
            };

            _context.Stones.Add(stone);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = stone.Id }, new
            {
                success = true,
                message = "Stone added successfully.",
                data = ToDto(stone)
            });
        }

        // PUT: /api/stones/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StoneUpsertRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "Invalid stone data.", errors = ModelState });
            }

            var stone = await _context.Stones.FindAsync(id);
            if (stone == null)
            {
                return NotFound(new { success = false, message = "Stone not found." });
            }

            stone.StoneType = request.StoneType.Trim();
            stone.StoneName = request.StoneName.Trim();
            stone.StoneSize = request.StoneSize.Trim();
            stone.StoneCategory = request.StoneCategory.Trim();
            stone.Count = request.Count!.Value;
            stone.Price = request.Price!.Value;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Stone updated successfully."
            });
        }

        // DELETE: /api/stones/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var stone = await _context.Stones.FindAsync(id);
            if (stone == null)
            {
                return NotFound(new { success = false, message = "Stone not found." });
            }

            _context.Stones.Remove(stone);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Stone deleted successfully."
            });
        }

        private static StoneDto ToDto(Stone s) => new()
        {
            Id = s.Id,
            StoneType = s.StoneType,
            StoneName = s.StoneName,
            StoneSize = s.StoneSize,
            StoneCategory = s.StoneCategory,
            Count = s.Count,
            Price = s.Price
        };

        // POST: /api/stones/bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> CreateBulk([FromBody] List<StoneUpsertRequest>? requests)
        {
            if (requests == null || requests.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Request body must contain at least one stone item."
                });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "One or more stone records are invalid.",
                    errors = ModelState
                });
            }

            var stones = requests.Select(r => new Stone
            {
                StoneType = r.StoneType.Trim(),
                StoneName = r.StoneName.Trim(),
                StoneSize = r.StoneSize.Trim(),
                StoneCategory = r.StoneCategory.Trim(),
                Count = r.Count!.Value,
                Price = r.Price!.Value,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            _context.Stones.AddRange(stones);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = $"{stones.Count} stone(s) added successfully.",
                count = stones.Count
            });
        }

    }
}
