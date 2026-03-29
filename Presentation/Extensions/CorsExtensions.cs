namespace Presentation.Extensions
{
    public static class CorsExtensions
    {
        public static void AddCustomCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowWebapp", builder =>
                {
                    builder.AllowAnyOrigin()   // Permite solicitudes desde cualquier origen.
                           .AllowAnyHeader()   // Permite cualquier encabezado en la solicitud.
                           .AllowAnyMethod();  // Permite cualquier método HTTP (GET, POST, PUT, DELETE, etc.).
                });
            });
        }
    }
}
