using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Data;
using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartCookieName = "BledMarketCartId";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Récupère l'identifiant du panier depuis le cookie persistant (3 jours),
        /// ou en crée un nouveau afin que le panier survive à la fermeture du navigateur
        /// et à l'expiration de la session de connexion (20 min).
        /// </summary>
        private string GetOrCreateCartId()
        {
            var cartId = Request.Cookies[CartCookieName];
            if (string.IsNullOrWhiteSpace(cartId))
            {
                cartId = Guid.NewGuid().ToString();
            }

            Response.Cookies.Append(CartCookieName, cartId, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(3),
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax
            });

            HttpContext.Session.SetString(CartCookieName, cartId);
            return cartId;
        }

        /// <summary>
        /// Supprime automatiquement les articles du panier inactifs depuis plus de 3 jours.
        /// </summary>
        private async Task CleanupExpiredCartItemsAsync()
        {
            var expirationThreshold = DateTime.Now.AddDays(-3);
            var expiredItems = await _context.CartItems
                .Where(c => c.UpdatedAt < expirationThreshold)
                .ToListAsync();

            if (expiredItems.Count > 0)
            {
                _context.CartItems.RemoveRange(expiredItems);
                await _context.SaveChangesAsync();
            }
        }

        // GET: /Cart/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            await CleanupExpiredCartItemsAsync();
            var cartId = GetOrCreateCartId();

            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .ThenInclude(p => p!.Category)
                .Where(c => c.CartId == cartId)
                .OrderByDescending(c => c.UpdatedAt)
                .ToListAsync();

            var offerId = await _context.DailyOfferIdAsync();
            ViewBag.OfferId = offerId;
            ViewBag.Total = cartItems.Sum(c => c.Product.PriceToday(offerId) * c.Quantity);
            ViewBag.TotalQuantity = cartItems.Sum(c => c.Quantity);

            return View(cartItems);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            await CleanupExpiredCartItemsAsync();

            if (quantity < 1)
            {
                TempData["ErrorMessage"] = "La quantité doit être supérieure ou égale à 1.";
                return RedirectToAction(nameof(Index));
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Le produit demandé est introuvable.";
                return RedirectToAction(nameof(Index));
            }

            if (product.Stock <= 0)
            {
                TempData["ErrorMessage"] = $"Le produit « {product.Name} » est actuellement en rupture de stock.";
                return RedirectToAction(nameof(Index));
            }

            var cartId = GetOrCreateCartId();
            var maxAllowed = Math.Min(product.Stock, 100);

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.CartId == cartId && c.ProductId == productId);

            if (existingItem != null)
            {
                var requestedQty = existingItem.Quantity + quantity;
                existingItem.Quantity = Math.Min(requestedQty, maxAllowed);
                existingItem.UpdatedAt = DateTime.Now;

                if (requestedQty > maxAllowed)
                {
                    TempData["WarningMessage"] = $"Stock maximum atteint ({maxAllowed}) pour « {product.Name} ».";
                }
                else
                {
                    TempData["SuccessMessage"] = $"Quantité mise à jour pour « {product.Name} ».";
                }
            }
            else
            {
                var finalQty = Math.Min(quantity, maxAllowed);
                var cartItem = new CartItem
                {
                    CartId = cartId,
                    ProductId = productId,
                    Quantity = finalQty,
                    UpdatedAt = DateTime.Now
                };

                _context.CartItems.Add(cartItem);

                if (quantity > maxAllowed)
                {
                    TempData["WarningMessage"] = $"« {product.Name} » ajouté (quantité ajustée au stock disponible : {maxAllowed}).";
                }
                else
                {
                    TempData["SuccessMessage"] = $"« {product.Name} » a été ajouté au panier.";
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/UpdateQuantity
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int id, int change)
        {
            await CleanupExpiredCartItemsAsync();
            var cartId = GetOrCreateCartId();

            var item = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id && c.CartId == cartId);

            if (item == null)
                return RedirectToAction(nameof(Index));

            var newQuantity = item.Quantity + change;

            if (newQuantity <= 0)
            {
                _context.CartItems.Remove(item);
                TempData["SuccessMessage"] = $"« {item.Product?.Name ?? "Article"} » a été retiré du panier.";
            }
            else
            {
                var stockLimit = item.Product != null ? Math.Min(item.Product.Stock, 100) : 100;

                if (stockLimit <= 0)
                {
                    _context.CartItems.Remove(item);
                    TempData["ErrorMessage"] = $"« {item.Product?.Name ?? "Article"} » n'est plus en stock et a été retiré.";
                }
                else if (newQuantity > stockLimit)
                {
                    item.Quantity = stockLimit;
                    item.UpdatedAt = DateTime.Now;
                    TempData["WarningMessage"] = $"Stock maximum atteint ({stockLimit}) pour « {item.Product?.Name} ».";
                }
                else
                {
                    item.Quantity = newQuantity;
                    item.UpdatedAt = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            await CleanupExpiredCartItemsAsync();
            var cartId = GetOrCreateCartId();

            var item = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id && c.CartId == cartId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"« {item.Product?.Name ?? "Article"} » a été supprimé du panier.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            await CleanupExpiredCartItemsAsync();
            var cartId = GetOrCreateCartId();

            var items = await _context.CartItems
                .Where(c => c.CartId == cartId)
                .ToListAsync();

            if (items.Count > 0)
            {
                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Votre panier a été vidé.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
