using Microsoft.AspNetCore.Mvc;

namespace MuratYilmaz.WebUI.ViewComponents
{
    public class AdminSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
           
            return View();
        }
    }
}