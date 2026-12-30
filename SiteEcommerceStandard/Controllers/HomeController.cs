using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiteEcommerceStandard.Data;
using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var featured = await _context.Products
            .Include(p => p.Category)
            .OrderByDescending(p => p.Popularity)
            .Take(3)
            .ToListAsync();

        ViewBag.OfferId = await _context.DailyOfferIdAsync();
        return View(featured);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // Page dédiée pour les codes d'erreur HTTP (404, 403, etc.)
    public IActionResult StatusCodePage(int code)
    {
        Response.StatusCode = code;
        ViewBag.StatusCode = code;
        return View("NotFound");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
