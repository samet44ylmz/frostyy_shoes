using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.ProductTypes.CreateProductType;
using MuratYilmaz.Application.Features.ProductTypes.DeleteProductType;
using MuratYilmaz.Application.Features.ProductTypes.GetAllProductTypes;
using MuratYilmaz.Application.Features.ProductTypes.UpdateProductType;
using System.Linq;

namespace MuratYilmaz.WebUI.Controllers
{
    [Authorize]
    public class ProductTypeController(IMediator mediator) : Controller
    {
        // 1. LİSTELEME (INDEX)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // GetAllProductTypesQueryHandler üzerinden verileri çeker
            var result = await mediator.Send(new GetAllProductTypesQuery());

            // Veri başarılıysa listeyi döner, değilse boş liste gönderir
            return View(result.IsSuccessful ? result.Data : new List<MuratYilmaz.Domain.Entities.ProductType>());
        }

        // 2. EKLEME (CREATE)
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductTypeCommand command)
        {
            // CreateProductTypeCommandHandler'ı tetikler
            var result = await mediator.Send(command);

            if (result.IsSuccessful)
            {
                return RedirectToAction(nameof(Index));
            }

            // TS.Result hata mesajını yakalar
            if (result.ErrorMessages != null && result.ErrorMessages.Any())
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessages.First());
            }

            return View(command);
        }

        // 3. GÜNCELLEME (EDIT)
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            // Formu doldurmak için ID ile komutu başlatır
            var command = new UpdateProductTypeCommand(id, "");
            return View(command);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateProductTypeCommand command)
        {
            // UpdateProductTypeCommandHandler üzerinden güncellemeyi yapar
            var result = await mediator.Send(command);

            if (result.IsSuccessful)
            {
                return RedirectToAction(nameof(Index));
            }

            // Hata mesajı yönetimi
            if (result.ErrorMessages != null && result.ErrorMessages.Any())
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessages.First());
            }

            return View(command);
        }

        // 4. SİLME (DELETE)
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            // DeleteProductTypeCommandHandler üzerinden kaydı siler ve cache temizler
            var result = await mediator.Send(new DeleteProductTypeCommand(id));

            if (!result.IsSuccessful)
            {
                TempData["Error"] = result.ErrorMessages?.FirstOrDefault() ?? "Silme işlemi başarısız.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}