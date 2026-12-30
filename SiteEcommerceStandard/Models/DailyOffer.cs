namespace SiteEcommerceStandard.Models
{
    // Offre du jour : un produit en stock, différent chaque jour, à -20 % jusqu'à minuit.
    public static class DailyOffer
    {
        public const int DiscountPercent = 20;

        public static DateTimeOffset EndsAt => new(DateTime.Today.AddDays(1));

        public static int? PickId(IReadOnlyList<int> inStockIds) =>
            inStockIds.Count == 0 ? null : inStockIds[DateOnly.FromDateTime(DateTime.Today).DayNumber % inStockIds.Count];

        public static decimal Discounted(decimal price) =>
            Math.Round(price * (100 - DiscountPercent) / 100m, 2, MidpointRounding.AwayFromZero);
    }
}
