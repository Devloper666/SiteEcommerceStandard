using System.ComponentModel.DataAnnotations;

namespace SiteEcommerceStandard.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public string CartId { get; set; } = string.Empty;

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
