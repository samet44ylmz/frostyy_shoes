using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.Categories.CreateCategory; //
using MuratYilmaz.Application.Features.Categories.DeleteCategory; // Namespace'i kontrol edin
using MuratYilmaz.Application.Features.Categories.GetAllCategories;
using MuratYilmaz.Application.Features.Categories.UpdateCategory; //
using System.Linq; // First() ve Any() metodları için gerekli

namespace MuratYilmaz.WebUI.Controllers
{
    [Authorize]
    public class CategoryController(IMediator mediator) : Controller
    {
        // 1. LİSTELEME (INDEX)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var query = new GetAllCategoriesQuery();
            var result = await mediator.Send(query);

            // Verileri tabloya gönderir
            return View(result.Data);
        }

        // 2. EKLEME - FORM (CREATE GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. EKLEME - KAYIT (CREATE POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryCommand command)
        {
            var result = await mediator.Send(command); //

            if (result.IsSuccessful)
            {
                return RedirectToAction(nameof(Index));
            }

            // TS.Result hata yönetimi
            if (result.ErrorMessages != null && result.ErrorMessages.Any())
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessages.First());
            }

            return View(command);
        }

        // 4. GÜNCELLEME - FORM (EDIT GET)
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            // İleride GetCategoryByIdQuery eklediğinde burayı güncelleyebilirsin
            var command = new UpdateCategoryCommand(id, "");
            return View(command);
        }

        // 5. GÜNCELLEME - KAYIT (EDIT POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateCategoryCommand command)
        {
            var result = await mediator.Send(command); //

            if (result.IsSuccessful)
            {
                return RedirectToAction(nameof(Index));
            }

            // Güncelleme hatası yönetimi
            if (result.ErrorMessages != null && result.ErrorMessages.Any())
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessages.First());
            }

            return View(command);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            // Silme komutunu MediatR üzerinden Handler'a gönderir
            var result = await mediator.Send(new DeleteCategoryByIdCommand(id));

            if (result.IsSuccessful)
            {
                // Başarılıysa listeye döner (Cache Handler tarafında silinmiş olmalı)
                return RedirectToAction(nameof(Index));
            }

            // Bir hata oluştuysa (Örn: Bu kategoriye bağlı ürünler varsa) kullanıcıyı uyarabilirsiniz
            TempData["ErrorMessage"] = result.ErrorMessages?.FirstOrDefault() ?? "Silme işlemi sırasında bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }
}