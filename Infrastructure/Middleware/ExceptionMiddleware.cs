using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Microsoft.AspNetCore.Http;
using Infrastructure.Identity.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceProvider _serviceProvider;

        public ExceptionMiddleware(RequestDelegate next, IServiceProvider serviceProvider)
        {
            _next = next;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            await LogErrorAsync(context, exception);

            context.Response.ContentType = "application/json";
            var response = context.Response;

            ApiResult errorResponse;
            response.StatusCode = (int)HttpStatusCode.InternalServerError;

            switch (exception)
            {
                case BusinessRuleViolationException _:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    errorResponse = new ApiResult(response.StatusCode, exception.Message);
                    break;

                case NotFoundException _:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    errorResponse = new ApiResult(response.StatusCode, exception.Message);
                    break;

                case UniqueConstraintViolationException _:
                    response.StatusCode = (int)HttpStatusCode.Conflict;
                    errorResponse = new ApiResult(response.StatusCode, exception.Message);
                    break;

                case TransactionFailedException _:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    errorResponse = new ApiResult(response.StatusCode, exception.Message);
                    break;

                case AuthenticationFailedException _:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    errorResponse = new ApiResult(response.StatusCode, exception.Message);
                    break;

                case TemporaryPasswordException ex:
                    response.StatusCode = (int)HttpStatusCode.PreconditionRequired;
                    errorResponse = new ApiResult<string>(response.StatusCode, ex.Token, ex.Message);
                    break;

                case DomainValidationException _:
                    response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                    errorResponse = new ApiResult(response.StatusCode, exception.Message);
                    break;

                default:
                    errorResponse = new ApiResult(response.StatusCode, "Ha ocurrido un error inesperado");
                    break;
            }

            var result = JsonConvert.SerializeObject(errorResponse);
            await context.Response.WriteAsync(result);
        }

        private async Task LogErrorAsync(HttpContext context, Exception exception)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var userAccess = scope.ServiceProvider.GetRequiredService<IUserAccessOperations>();
                var userInfo = userAccess.GetCurrentUser();
                var timestamp = DateTime.Now;

                var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
                DirectoryInfo? infraRoot = null;
                while (dir != null)
                {
                    if (File.Exists(Path.Combine(dir.FullName, "Infrastructure", "Infrastructure.csproj")))
                    {
                        infraRoot = new DirectoryInfo(Path.Combine(dir.FullName, "Infrastructure"));
                        break;
                    }
                    if (File.Exists(Path.Combine(dir.FullName, "Infrastructure.csproj")))
                    {
                        infraRoot = dir;
                        break;
                    }
                    dir = dir.Parent;
                }
                if (infraRoot == null)
                    throw new DirectoryNotFoundException("No se encontró Infrastructure.csproj para ubicar la carpeta de logs.");
                var logDirectory = Path.Combine(infraRoot.FullName, "Logs");
                Directory.CreateDirectory(logDirectory);

                var logFile = Path.Combine(logDirectory, $"{timestamp:yyyy-MM-dd}.txt");

                var files = Directory.GetFiles(logDirectory, "*.txt");
                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    if (DateTime.TryParseExact(fileName, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var fileDate))
                    {
                        if (fileDate < DateTime.Now.AddMonths(-6))
                        {
                            try { File.Delete(file); } catch { }
                        }
                    }
                }
                var token = context.Request.Headers["Authorization"].ToString()?.Replace("Bearer ", "");

                var logEntry = new StringBuilder();
                logEntry.AppendLine("--------------------------------");
                logEntry.AppendLine($"Timestamp: {timestamp:yyyy-MM-dd HH:mm:ss}");
                logEntry.AppendLine($"User Name: {userInfo.Names}");
                logEntry.AppendLine($"Token: {token ?? "N/A"}");
                logEntry.AppendLine($"Endpoint: {context.Request.Method} {context.Request.Path}");
                logEntry.AppendLine($"Error Message: {exception.Message}");
                logEntry.AppendLine($"Stack Trace: {exception.StackTrace}");
                logEntry.AppendLine("--------------------------------");

                await File.AppendAllTextAsync(logFile, logEntry.ToString());
            }
            catch (Exception logEx)
            {
                Console.WriteLine($"[ERROR][ExceptionMiddleware] No se pudo escribir el log: {logEx.Message}\n{logEx.StackTrace}");
            }
        }
    }
}
