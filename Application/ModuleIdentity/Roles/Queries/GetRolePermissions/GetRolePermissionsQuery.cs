using MediatR;
using Shared.Responses;
using Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions;

namespace Application.ModuleIdentity.Roles.Queries.GetRolePermissions
{
    public class GetRolePermissionsQuery : IRequest<ApiResult<List<PermissionDto>>>
    {
        public Guid RoleId { get; set; }
    }
}
