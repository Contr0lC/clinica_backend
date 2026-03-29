using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;

namespace Presentation.Extensions
{
    public static class SwaggerExtensions
    {
        public static void AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.OperationFilter<SecurityRequirementsOperationFilter>();

                options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
                {
                    Description = "Autorización: Usar Bearer. Ejemplo \"bearer {token}\"", // Mensaje de ayuda en Swagger
                    In = ParameterLocation.Header, // Ubicación del token en la solicitud (cabecera HTTP)
                    Name = "Authorization", // Nombre del parámetro en la cabecera
                    Type = SecuritySchemeType.ApiKey, // Tipo de esquema de seguridad
                    Scheme = "Bearer" // Esquema de autenticación utilizado
                });
            });
        }
    }
}
