using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Model;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class JewelleryCostingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JewelleryCostingsController(AppDbContext context)
        {
            _context = context;
        }

        // Request DTOs
        public class CostItemDto
        {
            public string Category { get; set; } = "Others";
            public string? CustomCategory { get; set; }
            public string? Description { get; set; }
            public decimal Quantity { get; set; }
            public decimal Rate { get; set; }
            public decimal Amount { get; set; }
        }

        public class JewelleryCostingDto
        {
            public string InvoiceNumber { get; set; } = string.Empty;
            public DateTime? InvoiceDate { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public string? CustomerPhone { get; set; }
            public string? CustomerAddress { get; set; }
            public string? ItemName { get; set; }
            public string? MetalPurity { get; set; }
            public decimal GrossWeight { get; set; }
            public decimal NetWeight { get; set; }
            public string? ItemDescription { get; set; }
            public decimal Discount { get; set; }
            public decimal TaxPercent { get; set; }
            public string? Notes { get; set; }
            public List<CostItemDto> Items { get; set; } = new();
        }

        // ==========================================
        // GET ALL + SEARCH
        // GET: /api/jewellerycostings?search=rahul
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var query = _context.JewelleryCostings
                .Include(c => c.Items)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c =>
                    c.InvoiceNumber.ToLower().Contains(term) ||
                    c.CustomerName.ToLower().Contains(term) ||
                    (c.CustomerPhone != null && c.CustomerPhone.ToLower().Contains(term)) ||
                    (c.ItemName != null && c.ItemName.ToLower().Contains(term)) ||
                    (c.MetalPurity != null && c.MetalPurity.ToLower().Contains(term)));
            }

            var list = await query
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            return Ok(new
            {
                success = true,
                count = list.Count,
                data = list
            });
        }

        // ==========================================
        // GET SINGLE BY ID
        // GET: /api/jewellerycostings/5
        // ==========================================
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var costing = await _context.JewelleryCostings
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (costing == null)
                return NotFound(new { success = false, message = "Costing invoice not found" });

            return Ok(new { success = true, data = costing });
        }

        // ==========================================
        // CREATE
        // POST: /api/jewellerycostings
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] JewelleryCostingDto dto)
        {
            var invoiceNo = dto.InvoiceNumber.Trim();
            var customer = dto.CustomerName.Trim();

            if (string.IsNullOrWhiteSpace(invoiceNo))
                return BadRequest(new { success = false, message = "Invoice number is required." });

            if (string.IsNullOrWhiteSpace(customer))
                return BadRequest(new { success = false, message = "Customer name is required." });

            var exists = await _context.JewelleryCostings
                .AnyAsync(c => c.InvoiceNumber == invoiceNo);

            if (exists)
                return BadRequest(new { success = false, message = $"Invoice number {invoiceNo} already exists." });

            var costing = new JewelleryCosting
            {
                InvoiceNumber = invoiceNo,
                InvoiceDate = (dto.InvoiceDate ?? DateTime.UtcNow).Date,
                CustomerName = customer,
                CustomerPhone = dto.CustomerPhone?.Trim(),
                CustomerAddress = dto.CustomerAddress?.Trim(),
                ItemName = dto.ItemName?.Trim(),
                MetalPurity = dto.MetalPurity?.Trim(),
                GrossWeight = dto.GrossWeight,
                NetWeight = dto.NetWeight,
                ItemDescription = dto.ItemDescription?.Trim(),
                Notes = dto.Notes?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            ApplyItemsAndTotals(costing, dto);

            _context.JewelleryCostings.Add(costing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = costing.Id }, new
            {
                success = true,
                message = $"Invoice {costing.InvoiceNumber} saved successfully.",
                data = costing
            });
        }

        // ==========================================
        // UPDATE
        // PUT: /api/jewellerycostings/5
        // ==========================================
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] JewelleryCostingDto dto)
        {
            var costing = await _context.JewelleryCostings
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (costing == null)
                return NotFound(new { success = false, message = "Costing invoice not found" });

            var invoiceNo = dto.InvoiceNumber.Trim();
            var customer = dto.CustomerName.Trim();

            if (string.IsNullOrWhiteSpace(invoiceNo))
                return BadRequest(new { success = false, message = "Invoice number is required." });

            if (string.IsNullOrWhiteSpace(customer))
                return BadRequest(new { success = false, message = "Customer name is required." });

            var duplicate = await _context.JewelleryCostings
                .AnyAsync(c => c.InvoiceNumber == invoiceNo && c.Id != id);

            if (duplicate)
                return BadRequest(new { success = false, message = $"Invoice number {invoiceNo} already exists." });

            costing.InvoiceNumber = invoiceNo;
            costing.InvoiceDate = (dto.InvoiceDate ?? costing.InvoiceDate).Date;
            costing.CustomerName = customer;
            costing.CustomerPhone = dto.CustomerPhone?.Trim();
            costing.CustomerAddress = dto.CustomerAddress?.Trim();
            costing.ItemName = dto.ItemName?.Trim();
            costing.MetalPurity = dto.MetalPurity?.Trim();
            costing.GrossWeight = dto.GrossWeight;
            costing.NetWeight = dto.NetWeight;
            costing.ItemDescription = dto.ItemDescription?.Trim();
            costing.Notes = dto.Notes?.Trim();

            // Replace child rows cleanly
            _context.JewelleryCostingItems.RemoveRange(costing.Items);
            costing.Items.Clear();

            ApplyItemsAndTotals(costing, dto);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = $"Invoice {costing.InvoiceNumber} updated successfully.",
                data = costing
            });
        }

        // ==========================================
        // DELETE
        // DELETE: /api/jewellerycostings/5
        // ==========================================
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var costing = await _context.JewelleryCostings
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (costing == null)
                return NotFound(new { success = false, message = "Costing invoice not found" });

            _context.JewelleryCostings.Remove(costing);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = $"Invoice {costing.InvoiceNumber} deleted successfully."
            });
        }

        // Server-side calculation so totals in SQL Server are always accurate
        private static void ApplyItemsAndTotals(JewelleryCosting costing, JewelleryCostingDto dto)
        {
            var items = (dto.Items ?? new List<CostItemDto>())
                .Select(i =>
                {
                    var qty = Math.Max(i.Quantity, 0);
                    var rate = Math.Max(i.Rate, 0);
                    var category = string.IsNullOrWhiteSpace(i.Category) ? "Others" : i.Category.Trim();

                    return new JewelleryCostingItem
                    {
                        Category = category,
                        CustomCategory = category == "Others" ? i.CustomCategory?.Trim() : null,
                        Description = i.Description?.Trim(),
                        Quantity = qty,
                        Rate = rate,
                        Amount = Math.Round(qty * rate, 2)
                    };
                })
                .ToList();

            var subtotal = Math.Round(items.Sum(i => i.Amount), 2);
            var discount = Math.Max(dto.Discount, 0);
            var discountAmount = Math.Round(Math.Min(discount, subtotal), 2);
            var taxableAmount = Math.Max(subtotal - discountAmount, 0);
            var taxPercent = Math.Max(dto.TaxPercent, 0);
            var taxAmount = Math.Round(taxableAmount * taxPercent / 100m, 2);
            var grandTotal = Math.Round(taxableAmount + taxAmount, 2);

            costing.Items = items;
            costing.Subtotal = subtotal;
            costing.Discount = discount;
            costing.DiscountAmount = discountAmount;
            costing.TaxPercent = taxPercent;
            costing.TaxAmount = taxAmount;
            costing.GrandTotal = grandTotal;
        }
    }
}