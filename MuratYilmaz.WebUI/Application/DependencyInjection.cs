using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MuratYilmaz.Application.Services;
using System.Reflection;

// Namespace'i tam olarak bu yapıyoruz:
namespace MuratYilmaz.WebUI.Application
{
    // Class 'public static' olmazsa Program.cs bunu göremez!
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(assembly);

            services.AddMediatR(conf =>
            {
                conf.RegisterServicesFromAssemblies(assembly);
            });

            services.AddValidatorsFromAssembly(assembly);
           

            return services;
        }
    }
}