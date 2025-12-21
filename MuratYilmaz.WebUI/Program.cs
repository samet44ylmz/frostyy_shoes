using Microsoft.AspNetCore.Identity;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// 1. Katmanlar (Aynen kalsın)
MuratYilmaz.WebUI.Application.DependencyInjection.AddApplication(builder.Services);
// Program.cs 16. Satır:
MuratYilmaz.WebUI.Insfracture.DependencyInjection.AddInfrastructure(builder.Services, builder.Configuration);// 2. COOKIE AYARLARI
// Bu blok, Identity'nin oluşturduğu çerezi (cookie) tanımasını sağlar.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/Login";
    options.Cookie.Name = "MuratYilmaz.Panel.Cookie";
    options.Cookie.HttpOnly = true; // Güvenlik için
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. PIPELINE SIRALAMASI (Burayı resimdeki gibi ama dikkatli yapalım)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); 
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SiteHome}/{action=Index}/{id?}");

app.UseAuthentication(); // Kimlik doğrulama her zaman Authorization'dan önce gelmeli
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();