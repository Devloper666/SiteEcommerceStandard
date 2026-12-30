using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Data;
using SiteEcommerceStandard.Models;
using SiteEcommerceStandard.ViewModels;

namespace SiteEcommerceStandard.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private const string CartCookieName = "BledMarketCartId";

        public OrdersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private string? GetCartId()
        {
            return Request.Cookies[CartCookieName];
        }

        // GET: /Orders/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cartId = GetCartId();
            if (string.IsNullOrEmpty(cartId))
                return RedirectToAction("Index", "Cart");

            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.CartId == cartId)
                .ToListAsync();

            if (!cartItems.Any())
                return RedirectToAction("Index", "Cart");

            var user = await _userManager.GetUserAsync(User);
            var offerId = await _context.DailyOfferIdAsync();
            ViewBag.OfferId = offerId;

            var model = new CheckoutViewModel
            {
                FullName = user != null ? $"{user.FirstName} {user.LastName}".Trim() : string.Empty,
                ShippingAddress = user?.Address ?? string.Empty,
                City = user?.City ?? string.Empty,
                PhoneNumber = user?.PhoneNumber ?? string.Empty,
                CartItems = cartItems,
                TotalAmount = cartItems.Sum(c => c.Product.PriceToday(offerId) * c.Quantity)
            };

            return View(model);
        }

        // POST: /Orders/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cartId = GetCartId();
            if (string.IsNullOrEmpty(cartId))
                return RedirectToAction("Index", "Cart");

            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.CartId == cartId)
                .ToListAsync();

            if (!cartItems.Any())
                return RedirectToAction("Index", "Cart");

            model.CartItems = cartItems;
            // Calculé avant la mise à jour du stock pour que le produit du jour ne change pas
            var offerId = await _context.DailyOfferIdAsync();
            ViewBag.OfferId = offerId;
            model.TotalAmount = cartItems.Sum(c => c.Product.PriceToday(offerId) * c.Quantity);

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // Transaction SQL pour garantir la cohérence du stock et l'unicité du numéro de commande
            await using var transaction = await _context.Database.BeginTransactionAsync();

            foreach (var item in cartItems)
            {
                if (item.Product == null)
                {
                    ModelState.AddModelError(string.Empty, "Un produit de votre panier n'est plus disponible.");
                }
                else if (item.Product.Stock < item.Quantity)
                {
                    ModelState.AddModelError(string.Empty, $"Stock insuffisant pour « {item.Product.Name} » (disponible : {item.Product.Stock}).");
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            // Numéro temporaire unique avant attribution du format final basé sur l'identifiant SQL
            var order = new Order
            {
                OrderNumber = $"TMP-{Guid.NewGuid():N}"[..20],
                OrderDate = DateTime.Now,
                Status = "Confirmée",
                TotalAmount = model.TotalAmount,
                FullName = model.FullName,
                ShippingAddress = model.ShippingAddress,
                City = model.City,
                PostalCode = model.PostalCode,
                PhoneNumber = model.PhoneNumber,
                UserId = user.Id
            };

            foreach (var item in cartItems)
            {
                var product = item.Product!;
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.PriceToday(offerId)
                });

                // Décrémentation atomique du stock et incrément de la popularité
                product.Stock -= item.Quantity;
                product.Popularity += item.Quantity;
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            // Génération définitive du numéro de commande unique : BM-2026-000001
            order.OrderNumber = $"BM-{DateTime.Now.Year}-{order.Id:D6}";
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return RedirectToAction("Confirmation", new { id = order.Id });
        }

        // GET: /Orders/Confirmation/5
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}