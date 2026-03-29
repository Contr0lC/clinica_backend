using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Roles.Commands.AssignPermissionsToRole
{
    public class AssignPermissionsToRoleCommand  : IRequest<ApiResult>
    {
        public Guid RoleId { get; set; }
        public List<Guid> PermissionIds { get; set; } = [];
    }
}
