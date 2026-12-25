using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Data;
using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedOrderStatuses =
        [
            "Confirmée",
            "En préparation",
            "Expédiée",
            "Livrée",
            "Annulée"
        ];

        private static readonly string[] AllowedImageExtensions =
        [
            ".jpg", ".jpeg", ".png", ".webp", ".gif"
        ];

        public AdminController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Admin
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.CategoryCount = await _context.Categories.CountAsync();
            ViewBag.OrderCount = await _context.Orders.CountAsync();
            ViewBag.TotalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            ViewBag.LowStockProducts = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .ToListAsync();

            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View(recentOrders);
        }

        // ==================== PRODUITS ====================

        // GET: /Admin/Products
        [HttpGet]
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            return View(products);
        }

        // GET: /Admin/CreateProduct
        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            await PopulateProductFormDataAsync();
            return View(new Product { Stock = 10 });
        }

        // POST: /Admin/CreateProduct
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(
            [Bind("Name,Description,Price,Region,Stock,ImageUrl,CategoryId")] Product product,
            IFormFile? imageFile)
        {
            ModelState.Remove(nameof(Product.Category));
            NormalizePriceModelState(product);

            if (product.Stock < 0)
            {
                ModelState.AddModelError(nameof(Product.Stock), "Le stock ne peut pas être négatif.");
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadedUrl = await SaveImageAsync(imageFile);
                if (uploadedUrl == null)
                {
                    ModelState.AddModelError(string.Empty, "Format d'image non pris en charge (.jpg, .jpeg, .png, .webp, .gif uniquement).");
                }
                else
                {
                    product.ImageUrl = uploadedUrl;
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateProductFormDataAsync(product.CategoryId);
                return View(product);
            }

            product.CreatedAt = DateTime.Now;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Le produit « {product.Name} » a été ajouté avec succès.";
            return RedirectToAction(nameof(Products));
        }

        // GET: /Admin/EditProduct/5
        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            await PopulateProductFormDataAsync(product.CategoryId);
            return View(product);
        }

        // POST: /Admin/EditProduct/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(
            int id,
            [Bind("Id,Name,Description,Price,Region,Stock,ImageUrl,Popularity,CategoryId")] Product product,
            IFormFile? imageFile)
        {
            if (id != product.Id)
                return NotFound();

            ModelState.Remove(nameof(Product.Category));
            NormalizePriceModelState(product);

            if (product.Stock < 0)
            {
                ModelState.AddModelError(nameof(Product.Stock), "Le stock ne peut pas être négatif.");
            }

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
                return NotFound();

            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadedUrl = await SaveImageAsync(imageFile);
                if (uploadedUrl == null)
                {
                    ModelState.AddModelError(string.Empty, "Format d'image non pris en charge (.jpg, .jpeg, .png, .webp, .gif uniquement).");
                }
                else
                {
                    product.ImageUrl = uploadedUrl;
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulateProductFormDataAsync(product.CategoryId);
                return View(product);
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Region = product.Region;
            existingProduct.Stock = product.Stock;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.Popularity = product.Popularity;
            existingProduct.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Le produit « {existingProduct.Name} » a été modifié avec succès.";
            return RedirectToAction(nameof(Products));
        }

        // GET: /Admin/DeleteProduct/5
        [HttpGet]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: /Admin/DeleteProduct/5
        [HttpPost, ActionName("DeleteProduct")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProductConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return RedirectToAction(nameof(Products));

            var isInOrders = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);
            if (isInOrders)
            {
                TempData["ErrorMessage"] = $"Impossible de supprimer « {product.Name} » car il figure dans une ou plusieurs commandes.";
                return RedirectToAction(nameof(Products));
            }

            var relatedCartItems = await _context.CartItems
                .Where(c => c.ProductId == id)
                .ToListAsync();

            if (relatedCartItems.Count > 0)
            {
                _context.CartItems.RemoveRange(relatedCartItems);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Le produit « {product.Name} » a été supprimé.";
            return RedirectToAction(nameof(Products));
        }

        // ==================== CATÉGORIES ====================

        // GET: /Admin/Categories
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        // GET: /Admin/CreateCategory
        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View(new Category());
        }

        // POST: /Admin/CreateCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory([Bind("Name,Description")] Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"La catégorie « {category.Name} » a été ajoutée avec succès.";
            return RedirectToAction(nameof(Categories));
        }

        // GET: /Admin/EditCategory/5
        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: /Admin/EditCategory/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, [Bind("Id,Name,Description")] Category category)
        {
            if (id != category.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(category);

            var existingCategory = await _context.Categories.FindAsync(id);
            if (existingCategory == null)
                return NotFound();

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"La catégorie « {existingCategory.Name} » a été modifiée avec succès.";
            return RedirectToAction(nameof(Categories));
        }

        // GET: /Admin/DeleteCategory/5
        [HttpGet]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: /Admin/DeleteCategory/5
        [HttpPost, ActionName("DeleteCategory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategoryConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return RedirectToAction(nameof(Categories));

            if (category.Products.Any())
            {
                TempData["ErrorMessage"] = $"Impossible de supprimer la catégorie « {category.Name} » car elle contient encore {category.Products.Count} produit(s).";
                return RedirectToAction(nameof(Categories));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"La catégorie « {category.Name} » a été supprimée.";
            return RedirectToAction(nameof(Categories));
        }

        // ==================== COMMANDES ====================

        // GET: /Admin/Orders
        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: /Admin/OrderDetails/5
        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            ViewBag.AllowedStatuses = AllowedOrderStatuses;
            return View(order);
        }

        // POST: /Admin/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                return NotFound();

            if (!AllowedOrderStatuses.Contains(status))
            {
                TempData["ErrorMessage"] = "Statut de commande invalide.";
                return RedirectToAction(nameof(OrderDetails), new { id });
            }

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Le statut de la commande {order.OrderNumber} a été mis à jour : {status}.";
            return RedirectToAction(nameof(OrderDetails), new { id });
        }

        // ==================== HELPERS ====================

        private void NormalizePriceModelState(Product product)
        {
            var rawPrice = Request.Form[nameof(Product.Price)].ToString().Trim();
            if (string.IsNullOrEmpty(rawPrice))
                return;

            var normalized = rawPrice.Replace(',', '.');
            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedPrice))
            {
                product.Price = parsedPrice;
                ModelState.Remove(nameof(Product.Price));

                if (parsedPrice < 0.01m || parsedPrice > 100000m)
                {
                    ModelState.AddModelError(nameof(Product.Price), "Le prix doit être compris entre 0.01 et 100000 TND.");
                }
            }
        }

        private async Task PopulateProductFormDataAsync(int? selectedCategoryId = null)
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);

            var imagesPath = Path.Combine(_env.WebRootPath, "images");
            if (Directory.Exists(imagesPath))
            {
                ViewBag.ExistingImages = Directory.GetFiles(imagesPath)
                    .Select(Path.GetFileName)
                    .Where(f => !string.IsNullOrEmpty(f))
                    .Select(f => "/images/" + f)
                    .OrderBy(f => f)
                    .ToList();
            }
            else
            {
                ViewBag.ExistingImages = new List<string>();
            }
        }

        private async Task<string?> SaveImageAsync(IFormFile imageFile)
        {
            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
                return null;

            var imagesDir = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(imagesDir);

            var uniqueName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(imagesDir, uniqueName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/images/" + uniqueName;
        }
    }
}
