//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using MuratYilmaz.Domain.Entities;
//using MuratYilmaz.WebUI.Infrastructure.Context;

//namespace MuratYilmaz.Web.Middlewares // Proje adın neyse ona göre güncelle
//{
//    public static class ExtensionsMiddleware
//    {
//        public static void CreateFirstUser(WebApplication app)
//        {
//            using (var scoped = app.Services.CreateScope())
//            {
//                // Ensure database is created and migrated
//                var dbContext = scoped.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//                dbContext.Database.EnsureCreated();
                
//                var userManager = scoped.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

//                // Eğer "admin" kullanıcı adıyla kimse yoksa
//                if (!userManager.Users.Any(p => p.UserName == "admin"))
//                {
//                    AppUser user = new()
//                    {
//                        UserName = "admin", // Burayı admin yapmışsın
//                        Email = "murat@gmail.com",
//                        FirstName = "Murat",
//                        LastName = "Yılmaz",
//                        EmailConfirmed = true
//                    };

//                    userManager.CreateAsync(user, "MuratYilmaz44").Wait(); // Şifreni basıyor
//                }
//            }
//        }
//    }
//}