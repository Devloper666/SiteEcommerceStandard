namespace SiteEcommerceStandard.Models
{
    // Offre du jour : un produit en stock, différent chaque jour, à -20 % jusqu'à minuit.
    public static class DailyOffer
    {
        public const int DiscountPercent = 20;

        public static DateTimeOffset EndsAt => new(DateTime.Today.AddDays(1));

        public static int? PickId(IReadOnlyList<int> inStockIds)
        {
            if (inStockIds.Count == 0)
                return null;

            var dayNumber = DateOnly.FromDateTime(DateTime.Today).DayNumber;
            return inStockIds.OrderByDescending(id => DailyScore(dayNumber, id)).First();
        }

        // Score déterministe par jour et par produit : évite que l'offre change si un autre article sort du stock
        private static uint DailyScore(int dayNumber, int productId)
        {
            unchecked
            {
                uint h = (uint)dayNumber * 0x9E3779B1u ^ (uint)productId * 0x85EBCA77u;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return h;
            }
        }

        public static decimal Discounted(decimal price) =>
            Math.Round(price * (100 - DiscountPercent) / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
