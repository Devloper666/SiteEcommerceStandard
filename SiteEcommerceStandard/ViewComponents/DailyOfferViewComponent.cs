using Microsoft.AspNetCore.Mvc;
using SiteEcommerceStandard.Data;

namespace SiteEcommerceStandard.ViewComponents
{
    public class DailyOfferViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public DailyOfferViewComponent(ApplicationDbContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var id = await _context.DailyOfferIdAsync();
            var product = id == null ? null : await _context.Products.FindAsync(id.Value);
            return product == null ? Content(string.Empty) : View(product);
        }
    }
}
