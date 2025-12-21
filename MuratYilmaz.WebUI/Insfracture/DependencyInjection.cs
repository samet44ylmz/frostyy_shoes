using GenericRepository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MuratYilmaz.Application.Services;
using MuratYilmaz.Domain.Entities;
using MuratYilmaz.Domain.Repositories;
using MuratYilmaz.Infrastructure.Repositories;
using MuratYilmaz.Infrastructure.Services;
using MuratYilmaz.WebUI.Application.Services;
using MuratYilmaz.WebUI.Infrastructure.Context;
using MuratYilmaz.WebUI.Insfracture.Services; // Sendeki klasör ismine göre güncellendi

namespace MuratYilmaz.WebUI.Insfracture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // 1. Veritabanı Bağlantısı (DbContext ismin: ApplicationDbContext)
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("SqlServer"));
            });

            services.AddScoped<IUnitOfWork>(srv => srv.GetRequiredService<ApplicationDbContext>());

            // 2. Identity Yapılandırması (Guid tipi kullandığın için böyle olmalı)
            services.AddIdentity<AppUser, IdentityRole<Guid>>(cfr =>
            {
                cfr.Password.RequiredLength = 1;
                cfr.Password.RequireNonAlphanumeric = false;
                cfr.Password.RequireUppercase = false;
                cfr.Password.RequireLowercase = false;
                cfr.Password.RequireDigit = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // 3. KRİTİK: Authentication Şeması
            // JwtBearerDefaults kısımlarını SİLDİK, sadece Identity Cookie şemasını bıraktık.
            services.AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
                options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
            });

            // 4. Servis ve Repository Kayıtları
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IContactInfoRepository, ContactInfoRepository>();
            services.AddScoped<IProductTypeRepository, ProductTypeRepository>();

            services.AddScoped<ICacheService, MemoryCacheService>();
            services.AddScoped<IJwtProvider, JwtProvider>();

            services.AddMemoryCache();

            return services;
        }
    }
}