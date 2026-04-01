using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Infrastructure.Identity.Interfaces;

namespace Infrastructure.Identity.Services
{
    public class UserAccessOperations : IUserAccessOperations
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserAccessOperations(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public (long Id, string Names, string Identification, IEnumerable<string> Roles) GetCurrentUser()
        {
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            var idClaim = claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var namesClaim = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "";
            var identificationClaim = claims?.FirstOrDefault(c => c.Type == "identification")?.Value ?? "";
            var roles = claims?.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value) ?? new List<string>();

            if (!long.TryParse(idClaim, out var id))
            {
                id = 0;
            }

            return (id, namesClaim, identificationClaim, roles);
        }

        public T SetAudit<T>(T entity, AuditOperation operation)
        {
            var (_, names, _, _) = GetCurrentUser();
            var user = string.IsNullOrWhiteSpace(names) ? "SYSTEM" : names;
            var now = DateTime.Now;

            var type = typeof(T);

            switch (operation)
            {
                case AuditOperation.Add:
                    SetIfExists(type, entity, "UsuarioCreacion", user);
                    SetIfExists(type, entity, "FechaHoraCreacion", now);
                    break;

                case AuditOperation.Update:
                    SetIfExists(type, entity, "UsuarioActualizacion", user);
                    SetIfExists(type, entity, "FechaHoraActualizacion", now);
                    break;

                case AuditOperation.Delete:
                    SetIfExists(type, entity, "UsuarioEliminacion", user);
                    SetIfExists(type, entity, "FechaHoraEliminacion", now);
                    SetIfExists(type, entity, "Activo", false);
                    break;
            }

            return entity;
        }

        private void SetIfExists<T>(Type type, T entity, string propName, object value)
        {
            var prop = type.GetProperty(propName);
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(entity, value);
            }
        }
    }
}
