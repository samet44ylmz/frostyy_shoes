using MediatR;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.ContactInfos.GetAllContactInfos;
using MuratYilmaz.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MuratYilmaz.WebUI.Controllers
{
    public class SiteContactController : Controller
    {
        private readonly IMediator _mediator;

        public SiteContactController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index()
        {
            // GetAllContactInfosQuery'yi gönderiyoruz
            var response = await _mediator.Send(new GetAllContactInfosQuery());

            if (response.IsSuccessful)
            {
                // Başarılıysa veriyi View'a gönder
                return View(response.Data);
            }

            // Hata varsa veya veri yoksa boş liste gönder ki sayfa patlamasın
            return View(new List<ContactInfo>());
        }
    }
}