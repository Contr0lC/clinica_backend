using Infrastructure.Mail;
using Infrastructure.Data.Seed;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Identity.Services;
using Infrastructure.Identity.Interfaces;
using Microsoft.Extensions.Configuration;
using Infrastructure.Data.Interfaces.Identity;
using Infrastructure.Data.Interfaces.Catalogo;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data.Interfaces.Productos;
using Infrastructure.Data.Repositories.Catalogo;
using Infrastructure.Data.Repositories.Identity;
using Infrastructure.Data.Repositories.Productos;

namespace Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<EmailSettings>(configuration.GetSection("EMAIL_SETTINGS"));
            services.AddScoped<IEmailSender, SmtpEmailSender>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Conexion")));

            services.AddScoped<ICryptoService, CryptoService>();
            services.AddScoped<ITokenGeneratorService, TokenGeneratorService>();
            services.AddScoped<IUserAccessOperations, UserAccessOperations>();

            services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped<IProveedorRepository, ProveedorRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IProductoFichaRepository, ProductoFichaRepository>();
            services.AddScoped<ISolicitudAbastecimientoRepository, SolicitudAbastecimientoRepository>();
            services.AddScoped<IInventarioRepository, InventarioRepository>();

            services.AddScoped<DatabaseSeeder>();
        }
    }
}
