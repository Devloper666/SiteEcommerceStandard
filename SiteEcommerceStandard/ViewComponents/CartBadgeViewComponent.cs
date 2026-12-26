using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Data;

namespace SiteEcommerceStandard.ViewComponents
{
    public class CartBadgeViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private const string CartCookieName = "BledMarketCartId";

        public CartBadgeViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cartId = HttpContext.Request.Cookies[CartCookieName];
            if (string.IsNullOrWhiteSpace(cartId))
                return View(0);

            var expirationThreshold = DateTime.Now.AddDays(-3);
            var count = await _context.CartItems
                .Where(c => c.CartId == cartId && c.UpdatedAt >= expirationThreshold)
                .SumAsync(c => (int?)c.Quantity) ?? 0;

            return View(count);
        }
    }
}
