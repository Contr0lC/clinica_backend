using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Roles.Queries.GetRoles
{
    public class GetRolesQuery : IRequest<ApiResult<List<RoleDto>>> { }
}
