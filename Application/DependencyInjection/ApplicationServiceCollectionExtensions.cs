using Application.ModuleCatalogo.Services;
using Application.ModuleIdentity.Services;
using Application.ModuleProductos.Services;
using Application.ModuleDashboard.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<AuthenticationAppService>();
            services.AddScoped<UserAppService>();
            services.AddScoped<RoleAppService>();

            services.AddScoped<ProveedorAppService>();
            services.AddScoped<CategoriaAppService>();
            services.AddScoped<ProductoAppService>();
            services.AddScoped<ProductoFichaAppService>();
            services.AddScoped<SolicitudAbastecimientoAppService>();
            services.AddScoped<InventarioAppService>();
            services.AddScoped<IDashboardAppService, DashboardAppService>();
        }
    }
}
