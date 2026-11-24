using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SiteEcommerceStandard.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required, StringLength(100)]
        public string Region { get; set; } = string.Empty;

        public int Stock { get; set; }

        public string? ImageUrl { get; set; }

        public int Popularity { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
