using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MuratYilmaz.Application.Features.Categories.GetAllCategories;
using MuratYilmaz.Application.Features.Products.CreateProduct;
using MuratYilmaz.Application.Features.Products.DeleteProductById;
using MuratYilmaz.Application.Features.Products.GetAllProducts;
using MuratYilmaz.Application.Features.Products.GetProductById;
using MuratYilmaz.Application.Features.Products.UpdateProduct;
using MuratYilmaz.Application.Features.ProductTypes.GetAllProductTypes;

namespace MuratYilmaz.WebUI.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(IMediator mediator, IWebHostEnvironment webHostEnvironment)
        {
            _mediator = mediator;
            _webHostEnvironment = webHostEnvironment;
        }

        // --- GÜNCELLENEN INDEX METODU (SAYFALAMA EKLENDİ) ---
        public async Task<IActionResult> Index(int page = 1)
        {
            ViewBag.ActiveController = "Products"; // Sidebar'da aktif görünmesi için

            // 1. Tüm veriyi çek
            var response = await _mediator.Send(new GetAllProductsQuery(null, null));
            var allProducts = response.Data ?? new List<Domain.Entities.Product>(); // Null gelirse boş liste yap

            // 2. Sayfalama Ayarları
            int pageSize = 10; // Sayfa başı 10 ürün
            int totalCount = allProducts.Count;
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            // Sayfa sayısı 1'den küçük olamaz
            if (page < 1) page = 1;
            // İstenen sayfa toplam sayfadan büyükse son sayfayı göster
            if (page > totalPages && totalPages > 0) page = totalPages;

            // 3. Veriyi Böl (Skip ve Take ile)
            var pagedProducts = allProducts
                                .Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            // 4. View'a Bilgi Gönder
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(pagedProducts);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.ActiveController = "Products";
            await LoadDropdowns();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductCommand command, IFormFile? imageFile)
        {
            ViewBag.ActiveController = "Products";

            // 1. Resim Yükleme
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images/products");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                command = command with { ImageUrl = "/images/products/" + fileName };
            }

            // 2. Kayıt İşlemi
            var result = await _mediator.Send(command);

            if (result.IsSuccessful)
            {
                TempData["Message"] = result.Data;
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = result.ErrorMessages?.FirstOrDefault();
            await LoadDropdowns();

            return View(command);
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            ViewBag.ActiveController = "Products";

            var result = await _mediator.Send(new GetProductByIdQuery(id));

            if (!result.IsSuccessful)
            {
                TempData["Error"] = "Ürün bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var product = result.Data;

            var updateCommand = new UpdateProductCommand(
                product.Id,
                product.Name,
                product.Description,
                product.Price.ToString(),
                product.ImageUrl,
                product.Gender,
                product.CategoryId ?? Guid.Empty,
                product.ProductTypeId ?? Guid.Empty
            );

            await LoadDropdowns();
            return View(updateCommand);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductCommand command, IFormFile? imageFile)
        {
            ViewBag.ActiveController = "Products";

            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images/products");
                if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                command = command with { ImageUrl = "/images/products/" + fileName };
            }

            var result = await _mediator.Send(command);

            if (result.IsSuccessful)
            {
                TempData["Message"] = result.Data;
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = result.ErrorMessages?.FirstOrDefault();
            await LoadDropdowns();

            return View(command);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteProductByIdCommand(id));

            if (result.IsSuccessful)
            {
                return Json(new { success = true, message = result.Data });
            }

            return Json(new { success = false, message = result.ErrorMessages?.FirstOrDefault() });
        }

        private async Task LoadDropdowns()
        {
            var categoriesResult = await _mediator.Send(new GetAllCategoriesQuery());
            var productTypesResult = await _mediator.Send(new GetAllProductTypesQuery());

            ViewBag.Categories = categoriesResult.IsSuccessful && categoriesResult.Data != null
                ? categoriesResult.Data.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList()
                : new List<SelectListItem>();

            ViewBag.ProductTypes = productTypesResult.IsSuccessful && productTypesResult.Data != null
                ? productTypesResult.Data.Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name }).ToList()
                : new List<SelectListItem>();
        }
    }
}