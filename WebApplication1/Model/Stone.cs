using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Model
{
    public class Stone
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StoneType { get; set; } = string.Empty;

        [Required]
        public string StoneName { get; set; } = string.Empty;

        [Required]
        public string StoneSize { get; set; } = string.Empty;

        [Required]
        public string StoneCategory { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int Count { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}