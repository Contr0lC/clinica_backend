using MediatR;
using Shared.Responses;
using Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions;

namespace Application.ModuleIdentity.Roles.Queries.GetUserPermissions
{
    public class GetUserPermissionsQuery : IRequest<ApiResult<List<PermissionDto>>> { }
}
