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

            // Génération d'un numéro de commande unique : BM-2026-000001
            var lastId = await _context.Orders.MaxAsync(o => (int?)o.Id) ?? 0;
            var orderNumber = $"BM-{DateTime.Now.Year}-{(lastId + 1):D6}";

            var order = new Order
            {
                OrderNumber = orderNumber,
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
                if (item.Product == null) continue;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.PriceToday(offerId)
                });

                // Mise à jour du stock et de la popularité
                item.Product.Stock = Math.Max(0, item.Product.Stock - item.Quantity);
                item.Product.Popularity += item.Quantity;
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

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