using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace WebApplication1.Model
{
    public class JewelleryCostingItem
    {
        [Key]
        public int Id { get; set; }

        public int JewelleryCostingId { get; set; }

        [JsonIgnore] // Prevents circular reference error in JSON response
        [ForeignKey(nameof(JewelleryCostingId))]
        public JewelleryCosting? JewelleryCosting { get; set; }

        [Required]
        public string Category { get; set; } = "Others";

        public string? CustomCategory { get; set; }
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
    }
}