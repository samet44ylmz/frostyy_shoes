using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.Users.CreateUser;
using MuratYilmaz.Application.Features.Users.DeleteUser;
using MuratYilmaz.Application.Features.Users.GetAllUsersQuery;
using MuratYilmaz.Application.Features.Users.GetUserById;
using MuratYilmaz.Application.Features.Users.UpdateUser;

namespace MuratYilmaz.WebUI.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ActiveController = "Users";
            var response = await _mediator.Send(new GetAllUsersQuery());

            // ESKİ HALİ (HATALI): return View(response);

            // YENİ HALİ (DOĞRU): Kutunun içindeki veriyi (.Data) gönderiyoruz
            return View(response.Data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.ActiveController = "Users";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserCommand request)
        {
            ViewBag.ActiveController = "Users";
            var response = await _mediator.Send(request);

            if (!response.IsSuccessful)
            {
                // Hata varsa View'a hatayı gönderiyoruz
                ViewBag.Error = response.ErrorMessages; // veya response.Errors[0]
                return View(request);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteUserByIdCommand(id));
            // Silme işleminden sonra listeye dön
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            // Record 5 parametre beklediği için ID dışındakileri boş geçiyoruz
            var result = await _mediator.Send(new GetUserByIdQuery(id, "", "", "", ""));

            if (!result.IsSuccessful) return RedirectToAction("Index");

            // Gelen veriyi UpdateUserCommand nesnesine aktar
            var command = new UpdateUserCommand(
                result.Data.Id,
                result.Data.FirstName,
                result.Data.LastName,
                result.Data.UserName,
                result.Data.Email,
                null); // Şifre boş gelir

            return View(command);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateUserCommand request)
        {
            ViewBag.ActiveController = "Users";
            var response = await _mediator.Send(request);

            if (!response.IsSuccessful)
            {
                ViewBag.Error = response.ErrorMessages;
                return View(request);
            }

            return RedirectToAction("Index");
        }
    }
}