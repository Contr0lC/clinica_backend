using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Domain.Shared.Queues;
using Domain.Shared.Events;
using Domain.Messaging.Repositories;
using Domain.ModuleIdentity.Roles.Repositories;
using Domain.ModuleIdentity.Users.Repositories;
using Domain.ModuleIdentity.Authentication.Events;
using Domain.ModuleIdentity.Authentication.Repositories;

using Infrastructure.Export;
using Infrastructure.Data.Seed;
using Infrastructure.Data.Events;
using Infrastructure.Data.Context;
using Infrastructure.Identity.Services;
using Infrastructure.Services.Builders;
using Infrastructure.Identity.Interfaces;
using Infrastructure.Data.Mappers.Identity;
using Infrastructure.Data.Repositories.Queues;
using Infrastructure.Data.Repositories.Identity;
using Infrastructure.Data.Repositories.Communication;

namespace Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Conexion")));

            services.AddScoped<ICryptoService, CryptoService>();
            services.AddScoped<ITokenGeneratorService, TokenGeneratorService>();
            services.AddScoped<IUserAccessOperations, UserAccessOperations>();
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<QueuedHostedService>();
            services.AddScoped<IUserAccessOperations, UserAccessOperations>();

            // Comunication
            services.AddScoped<IMessageSenderRepository, MessageSenderRepository>();
            services.AddScoped<IEventPublisher<ForgotPasswordEvent>, ForgetPasswordEventPublisher>();

            // Identity
            services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<AuthenticationMapperInfra>();
            services.AddScoped<RoleMapperInfra>();

            // Builder
            services.AddScoped<ForgotPasswordEmailBuilder>();

            // Mapper
            services.AddScoped<UserMapperInfra>();

            // Export
            services.AddScoped<IExcelExportService, ExcelExportService>();

            // Seeder
            services.AddScoped<DatabaseSeeder>();
        }
    }
}
