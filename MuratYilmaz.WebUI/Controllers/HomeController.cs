using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.WebUI.Infrastructure.Context;


[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        // 1. Ýstatistikleri çek
        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.CategoryCount = await _context.Categories.CountAsync();

        // 2. Sadece son eklenen 5 ürünü çek
        var lastFiveProducts = await _context.Products
            .Include(p => p.Category) // Kategori ismini gösterebilmek için gerekli
            .OrderByDescending(p => p.Id) // En yeni ekleneni en üste getir
            .Take(5) // Sadece 5 tane al
            .ToListAsync();

        return View(lastFiveProducts);
    }
}