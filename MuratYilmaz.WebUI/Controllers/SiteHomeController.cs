using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.WebUI.Infrastructure.Context; // Context yolun
using System;
using System.Linq;

namespace MuratYilmaz.Web.Controllers
{
    public class SiteHomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SiteHomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Anasayfa ürünlerini getirir (son eklenen 5)
            var products = _context.Products
                .OrderByDescending(x => x.Id)
                .Take(5)
                .ToList();
            return View(products);
        }

        // BU METOT POPUP İÇİN ŞART
        [HttpGet]
        public IActionResult GetProductQuickView(Guid id)
        {
            var product = _context.Products
                .Include(x => x.Category)
                .Include(x => x.ProductType)
                .FirstOrDefault(x => x.Id == id);

            if (product == null) return NotFound();

            return Json(new
            {
                id = product.Id,
                name = product.Name,
                price = product.Price.ToString("C2"),
                description = product.Description,
                imageUrl = product.ImageUrl,
                categoryName = product.Category?.Name,
                typeName = product.ProductType?.Name ,
                gender = product.Gender 
            });
        }
    }
}