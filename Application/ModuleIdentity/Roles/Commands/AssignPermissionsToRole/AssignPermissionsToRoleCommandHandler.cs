using MediatR;
using Shared.Responses;
using Domain.ModuleIdentity.Roles.Repositories;

namespace Application.ModuleIdentity.Roles.Commands.AssignPermissionsToRole
{
    public class AssignPermissionsToRoleCommandHandler : IRequestHandler<AssignPermissionsToRoleCommand, ApiResult>
    {
        private readonly IRoleRepository _repository;

        public AssignPermissionsToRoleCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(AssignPermissionsToRoleCommand request, CancellationToken cancellationToken)
        {
            await _repository.AssignPermissionsAsync(request.RoleId, request.PermissionIds);
            return new ApiResult(200, "Permisos asignados correctamente al rol.");
        }
    }
}
