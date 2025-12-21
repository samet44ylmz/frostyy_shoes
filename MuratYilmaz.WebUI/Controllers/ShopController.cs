using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.WebUI.Infrastructure.Context;
using System;
using System.Linq;

namespace MuratYilmaz.Web.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(Guid? categoryId, Guid? typeId)
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.ProductTypes = _context.ProductTypes.ToList();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedType = typeId;

            var products = _context.Products.AsQueryable();

            if (categoryId.HasValue && categoryId != Guid.Empty)
                products = products.Where(x => x.CategoryId == categoryId.Value);

            if (typeId.HasValue && typeId != Guid.Empty)
                products = products.Where(x => x.ProductTypeId == typeId.Value);

            return View(products.OrderByDescending(x => x.Id).ToList());
        }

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
                categoryName = product.Category?.Name ?? "Genel",
                typeName = product.ProductType?.Name ?? "Standart",
                gender = product.Gender ?? "Belirtilmemiş"
            });
        }
    }
}