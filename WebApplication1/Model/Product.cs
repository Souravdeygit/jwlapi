using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Model
{
    public class Product
    {
        public int Id { get; set; }                // Primary key
        public string Name { get; set; } = null!;  // Product name

        public string email { get; set; }

        public string password { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }         // Product price
        public int Stock { get; set; }             // Available stock quantity
        public string? Description { get; set; }   // Optional description field

    }

}
