using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Data;
using SiteEcommerceStandard.ViewModels;

namespace SiteEcommerceStandard.Controllers
{
    public class ProductsController : Controller
    {
        private const int PageSize = 6;
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Products
        [HttpGet]
        public async Task<IActionResult> Index(
            string? search, int? categoryId, string? region,
            decimal? minPrice, decimal? maxPrice, string? sortOrder, bool inStock = false, int page = 1)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            if (!string.IsNullOrWhiteSpace(region))
                query = query.Where(p => p.Region == region);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice);

            if (inStock)
                query = query.Where(p => p.Stock > 0);

            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
                "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                _ => query.OrderByDescending(p => p.Popularity).ThenBy(p => p.Id)
            };

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            var model = new CatalogViewModel
            {
                Products = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync(),
                Categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync(),
                Regions = await _context.Products.Select(p => p.Region).Distinct().OrderBy(r => r).ToListAsync(),
                Search = search,
                CategoryId = categoryId,
                Region = region,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SortOrder = sortOrder ?? "popularity",
                InStock = inStock,
                Page = page,
                TotalPages = totalPages,
                TotalItems = totalItems
            };

            ViewBag.OfferId = await _context.DailyOfferIdAsync();
            return View(model);
        }

        // GET: /Products/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            ViewBag.OfferId = await _context.DailyOfferIdAsync();
            return View(product);
        }
    }
}
