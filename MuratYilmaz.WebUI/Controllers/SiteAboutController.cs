using Microsoft.AspNetCore.Mvc;

namespace MuratYilmaz.Web.Controllers
{
    public class SiteAboutController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }
    }
}