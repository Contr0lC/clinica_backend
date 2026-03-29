using MediatR;
using Shared.Responses;
using Domain.ModuleIdentity.Roles.Repositories;
using Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions;

namespace Application.ModuleIdentity.Roles.Queries.GetRolePermissions
{
    public class GetRolePermissionsQueryHandler
        : IRequestHandler<GetRolePermissionsQuery, ApiResult<List<PermissionDto>>>
    {
        private readonly IRoleRepository _repository;

        public GetRolePermissionsQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult<List<PermissionDto>>> Handle(GetRolePermissionsQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _repository.GetRolePermissionsAsync(request.RoleId);

            var result = permissions
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Code = p.Code.ToString(),
                    Description = p.Description
                })
                .ToList();

            var message = result.Any()
                ? "Permisos del rol"
                : "El rol no tiene permisos asignados";

            return new ApiResult<List<PermissionDto>>(200, result, message);
        }
    }
}
