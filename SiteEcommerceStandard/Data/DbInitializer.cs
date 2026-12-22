using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.Data
{
    public static class DbInitializer
    {
        public static void Seed(IApplicationBuilder applicationBuilder)
        {
            using var serviceScope = applicationBuilder.ApplicationServices.CreateScope();
            var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Ne pas réinsérer les données si les catégories existent déjà
            if (context.Categories.Any())
                return;

            var categories = new List<Category>
            {
                new Category { Name = "Huiles & Olives", Description = "Huile d'olive extra vierge et olives traditionnelles de Tunisie." },
                new Category { Name = "Dattes & Fruits secs", Description = "Deglet Nour et fruits secs authentiques du sud tunisien." },
                new Category { Name = "Épices & Harissa", Description = "Harissa traditionnelle, tabel, karouia et épices du terroir." },
                new Category { Name = "Miel & Confitures", Description = "Miels naturels de montagne et confitures artisanales." },
                new Category { Name = "Artisanat & Poterie", Description = "Poterie traditionnelle et articles faits main." }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            var products = new List<Product>
            {
                new Product
                {
                    Name = "Huile d'Olive Extra Vierge (1L)",
                    Description = "Huile d'olive tunisienne première pression à froid, goût fruité et authentique.",
                    Price = 32.50m,
                    Region = "Sfax",
                    Stock = 50,
                    Popularity = 98,
                    ImageUrl = "/images/huile-olive.jpg",
                    CategoryId = categories[0].Id
                },
                new Product
                {
                    Name = "Dattes Deglet Nour Branchées (1kg)",
                    Description = "Dattes Deglet Nour de première qualité, récoltées dans les oasis de Tozeur.",
                    Price = 18.00m,
                    Region = "Tozeur",
                    Stock = 80,
                    Popularity = 95,
                    ImageUrl = "/images/dattes.jpg",
                    CategoryId = categories[1].Id
                },
                new Product
                {
                    Name = "Harissa Traditionnelle Diari (380g)",
                    Description = "Harissa artisanale préparée au piment séché au soleil, ail et carvi.",
                    Price = 9.50m,
                    Region = "Cap Bon",
                    Stock = 100,
                    Popularity = 92,
                    ImageUrl = "/images/harissa.jpg",
                    CategoryId = categories[2].Id
                },
                new Product
                {
                    Name = "Miel de Thym Naturel (500g)",
                    Description = "Miel pur et naturel récolté dans les montagnes de Kroumirie.",
                    Price = 45.00m,
                    Region = "Jendouba",
                    Stock = 30,
                    Popularity = 89,
                    ImageUrl = "/images/miel.jpg",
                    CategoryId = categories[3].Id
                },
                new Product
                {
                    Name = "Henné & Épices de Gabès (Pack)",
                    Description = "Assortiment d'épices authentiques de Gabès : tabel, curcuma, piment rouge.",
                    Price = 14.00m,
                    Region = "Gabès",
                    Stock = 60,
                    Popularity = 85,
                    ImageUrl = "/images/epices.jpg",
                    CategoryId = categories[2].Id
                },
                new Product
                {
                    Name = "Plat en Poterie Peint à la Main",
                    Description = "Poterie artisanale tunisienne décorée à la main, idéale pour la table.",
                    Price = 28.00m,
                    Region = "Nabeul",
                    Stock = 25,
                    Popularity = 88,
                    ImageUrl = "/images/poterie.jpg",
                    CategoryId = categories[4].Id
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}