using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.ViewModels
{
    public class CatalogViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<string> Regions { get; set; } = new();

        // Filtres actifs
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public string? Region { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string SortOrder { get; set; } = "popularity";

        public bool InStock { get; set; }

        // Pagination
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
    }
}
