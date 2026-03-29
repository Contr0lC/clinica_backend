using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions
{
    public class GetAllModulesWithPermissionsQuery : IRequest<ApiResult<List<ModulePermissionsDto>>> { }
}
