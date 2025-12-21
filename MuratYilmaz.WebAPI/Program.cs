using MuratYilmaz.Application;
using MuratYilmaz.Infrastructure;
using MuratYilmaz.Web.Middlewares; // Proje adýn farklýysa ampulden düzelt
using Microsoft.AspNetCore.OData;

var builder = WebApplication.CreateBuilder(args);

// --- SERVÝS KAYITLARI (BUILDER) ---

// 1. MVC Desteðini ekle (API'deki AddControllers yerine bu gelir)
builder.Services.AddControllersWithViews().AddOData(action =>
{
    action.EnableQueryFeatures();
});

// 2. Senin Katmanlarýný Tanýt (Beyin Nakli Burasý)
builder.Services.AddApplication(); // MediatR ve Mapper'lar burada ayaða kalkar
builder.Services.AddInfrastructure(builder.Configuration); // DbContext ve Repository'ler burada

// 3. Response Compression (API'den aldýk)
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// 4. Hata Yönetimi
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// --- MIDDLEWARE HATTI (APP) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// 5. Statik Dosyalar (Resim, CSS, JS için ÞART)
app.UseStaticFiles();

app.UseRouting();

// 6. Kimlik Doðrulama (Login yapacaksan bunlar durmalý)
app.UseAuthentication();
app.UseAuthorization();

app.UseResponseCompression();

// 7. Ýlk Kullanýcýyý Oluþtur (Senin özel middleware'in)
ExtensionsMiddleware.CreateFirstUser(app);

// 8. MVC Rota Tanýmý (Siteye girince ilk nereye gitsin?)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();