using Application.DependencyInjection;
using Infrastructure.DependencyInjection;

namespace Presentation.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplicationModules(this IServiceCollection services, IConfiguration configuration)
        {

            ApplicationServiceCollectionExtensions.AddApplicationServices(services);
            InfrastructureServiceCollectionExtensions.AddInfrastructureServices(services, configuration);
        }
    }
}
