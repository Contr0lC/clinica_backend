using MediatR;
using Shared.Responses;
using Domain.ModuleIdentity.Roles.Repositories;
using Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions;

namespace Application.ModuleIdentity.Roles.Queries.GetUserPermissions
{
    public class GetUserPermissionsQueryHandler
            : IRequestHandler<GetUserPermissionsQuery, ApiResult<List<PermissionDto>>>
    {
        private readonly IRoleRepository _repository;

        public GetUserPermissionsQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult<List<PermissionDto>>> Handle(
            GetUserPermissionsQuery request,
            CancellationToken cancellationToken)
        {
            var permissions = await _repository.GetUserPermissionsAsync();

            var result = permissions
                .Select(p => new PermissionDto
                {
                    Id = p.Id,
                    Code = p.Code.ToString(),
                    Description = p.Description
                })
                .ToList();

            var message = result.Any()
                ? "Permisos del usuario"
                : "El usuario no tiene permisos asignados";

            return new ApiResult<List<PermissionDto>>(200, result, message);
        }
    }
}
