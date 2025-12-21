using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.ContactInfos.CreateContactInfo;
using MuratYilmaz.Application.Features.ContactInfos.DeleteContactInfoById;
using MuratYilmaz.Application.Features.ContactInfos.GetAllContactInfos;
using MuratYilmaz.Application.Features.ContactInfos.GetContactInfoById;
using MuratYilmaz.Application.Features.ContactInfos.UpdateContactInfo;
using MuratYilmaz.WebUI.Application.Features.ContactInfos.CreateContactInfo;

namespace MuratYilmaz.WebUI.Controllers
{
    [Authorize]
    public class ContactInfoController : Controller
    {
        private readonly IMediator _mediator;

        public ContactInfoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            var response = await _mediator.Send(new GetAllContactInfosQuery());
            return View(response.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateContactInfoCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.IsSuccessful)
            {
                TempData["Message"] = result.Data;
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = result.ErrorMessages?.FirstOrDefault();
            return View(command);
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var result = await _mediator.Send(new GetContactInfoByIdQuery(id));

            if (!result.IsSuccessful)
            {
                return RedirectToAction(nameof(Index));
            }

            var data = result.Data;
            // Record olduğu için constructorda veriyoruz
            var command = new UpdateContactInfoCommand(
                data.Id,
                data.Title,
                data.Content,
                data.Description,
                data.Icon
            );

            return View(command);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateContactInfoCommand command)
        {
            var result = await _mediator.Send(command);

            if (result.IsSuccessful)
            {
                TempData["Message"] = result.Data;
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = result.ErrorMessages?.FirstOrDefault();
            return View(command);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteContactInfoByIdCommand(id));

            if (result.IsSuccessful)
            {
                return Json(new { success = true, message = result.Data });
            }

            return Json(new { success = false, message = result.ErrorMessages?.FirstOrDefault() });
        }
    }
}