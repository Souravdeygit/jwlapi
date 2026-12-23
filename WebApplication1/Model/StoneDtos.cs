using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class StoneDto
    {
        public int Id { get; set; }
        public string StoneType { get; set; } = string.Empty;
        public string StoneName { get; set; } = string.Empty;
        public string StoneSize { get; set; } = string.Empty;
        public string StoneCategory { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Price { get; set; }
    }

    public class StoneUpsertRequest
    {
        [Required(ErrorMessage = "StoneType is required.")]
        public string StoneType { get; set; } = string.Empty;

        [Required(ErrorMessage = "StoneName is required.")]
        public string StoneName { get; set; } = string.Empty;

        [Required(ErrorMessage = "StoneSize is required.")]
        public string StoneSize { get; set; } = string.Empty;

        [Required(ErrorMessage = "StoneCategory is required.")]
        public string StoneCategory { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Count must be 0 or greater.")]
        public int? Count { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be 0 or greater.")]
        public decimal? Price { get; set; }
    }
}
