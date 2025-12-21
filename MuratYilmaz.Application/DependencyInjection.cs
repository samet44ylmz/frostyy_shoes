using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

// HATA BURADAYDI: Burası "WebUI" olmalı ki Program.cs bulabilsin
namespace MuratYilmaz.WebUI.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(assembly);

            services.AddMediatR(conf =>
            {
                conf.RegisterServicesFromAssemblies(assembly);
                // ValidationBehavior hata veriyorsa aşağıdaki satırı sil:
                // conf.AddOpenBehavior(typeof(ValidationBehavior<,>)); 
            });

            services.AddValidatorsFromAssembly(assembly);

            return services;
        }
    }
}