using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.Auth.Login;
using MuratYilmaz.Domain.Entities;
using System.Linq;

namespace MuratYilmaz.WebUI.Controllers
{

    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(IMediator mediator, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _mediator = mediator;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Kullanıcı zaten oturum açmışsa direkt Anasayfaya gönder
            if (User.Identity!.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginCommand request)
        {
            // Model kuralları geçerli mi kontrol et
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            // 1. Mediator ile şifre doğrulaması yapılıyor
            var response = await _mediator.Send(request);

            if (!response.IsSuccessful)
            {
                // Hata mesajını al ve ekranda göster
                string hataMesaji = response.ErrorMessages?.FirstOrDefault() ?? "Giriş işlemi başarısız.";
                ViewBag.Error = hataMesaji;
                ModelState.AddModelError("", hataMesaji);
                return View(request);
            }

            // 2. Kullanıcıyı Email veya Kullanıcı Adı ile veritabanından bul
            var user = await _userManager.FindByEmailAsync(request.EmailOrUserName);
            if (user == null)
            {
                user = await _userManager.FindByNameAsync(request.EmailOrUserName);
            }

            if (user != null)
            {
                // Önceki oturum kalıntılarını temizle
                await _signInManager.SignOutAsync();

                // KRİTİK: Güvenlik damgasını yenile (Döngü hatasını çözen kısım)
                await _userManager.UpdateSecurityStampAsync(user);

                // 3. Oturumu Başlat
                // Not: SignInAsync geriye değer dönmez, bu yüzden 'var result =' yazmıyoruz
                await _signInManager.SignInAsync(user, isPersistent: false);

                // Başarılı girişten sonra Anasayfaya yönlendir
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Kullanıcı bilgileri doğrulanamadı.";
            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}