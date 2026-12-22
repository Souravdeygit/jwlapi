using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Model
{
    public class JewelleryCosting
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow.Date;

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }

        public string? ItemName { get; set; }
        public string? MetalPurity { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal GrossWeight { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal NetWeight { get; set; }

        public string? ItemDescription { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<JewelleryCostingItem> Items { get; set; } = new();
    }
}