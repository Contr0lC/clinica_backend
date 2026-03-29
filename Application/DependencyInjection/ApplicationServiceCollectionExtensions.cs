using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Application.ModuleIdentity.Authentication.Mappers;
using Application.ModuleIdentity.Authentication.Validators;

namespace Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            // Autenticación
            services.AddScoped<AuthenticationMapperApp>();
            services.AddScoped<AuthenticationValidator>();
        }
    }
}
