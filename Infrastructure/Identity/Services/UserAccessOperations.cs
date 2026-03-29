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

        public (Guid Id, string Names, string Identification, IEnumerable<string> Roles) GetCurrentUser()
        {
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            var idClaim = claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var namesClaim = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value ?? "";
            var identificationClaim = claims?.FirstOrDefault(c => c.Type == "identification")?.Value ?? "";
            var roles = claims?.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value) ?? new List<string>();

            if (!Guid.TryParse(idClaim, out var id))
            {
                id = Guid.Empty;
            }

            return (id, namesClaim, identificationClaim, roles);
        }

        public T SetAudit<T>(T entity, AuditOperation operation)
        {
            var (id, names, identification, roles) = GetCurrentUser();
            var user = string.IsNullOrWhiteSpace(names) ? "SYSTEM" : names;
            var ip = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "::1";
            var now = DateTime.Now;

            var type = typeof(T);

            switch (operation)
            {
                case AuditOperation.Add:
                    SetIfExists(type, entity, "CreateUser", user);
                    SetIfExists(type, entity, "CreateDate", now);
                    SetIfExists(type, entity, "CreateIp", ip);
                    break;

                case AuditOperation.Update:
                    SetIfExists(type, entity, "UpdateUser", user);
                    SetIfExists(type, entity, "UpdateDate", now);
                    SetIfExists(type, entity, "UpdateIp", ip);
                    break;

                case AuditOperation.Delete:
                    SetIfExists(type, entity, "DeleteUser", user);
                    SetIfExists(type, entity, "DeleteDate", now);
                    SetIfExists(type, entity, "DeleteIp", ip);
                    SetIfExists(type, entity, "Active", false);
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