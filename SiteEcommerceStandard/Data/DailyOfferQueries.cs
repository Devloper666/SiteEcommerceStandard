using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.Data
{
    public static class DailyOfferQueries
    {
        public static async Task<int?> DailyOfferIdAsync(this ApplicationDbContext context) =>
            DailyOffer.PickId(await context.Products.Where(p => p.Stock > 0).OrderBy(p => p.Id).Select(p => p.Id).ToListAsync());

        // Prix réellement facturé : remisé seulement pour le produit du jour
        public static decimal PriceToday(this Product? product, int? offerId) =>
            product == null ? 0m : product.Id == offerId ? DailyOffer.Discounted(product.Price) : product.Price;
    }
}
