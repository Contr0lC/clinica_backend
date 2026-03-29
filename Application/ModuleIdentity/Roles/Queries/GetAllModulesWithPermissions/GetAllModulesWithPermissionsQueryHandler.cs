using MediatR;
using Shared.Responses;
using Domain.ModuleIdentity.Roles.Repositories;

namespace Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions
{
    public class GetAllModulesWithPermissionsQueryHandler : IRequestHandler<GetAllModulesWithPermissionsQuery, ApiResult<List<ModulePermissionsDto>>>
    {
        private readonly IRoleRepository _repository;

        public GetAllModulesWithPermissionsQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult<List<ModulePermissionsDto>>> Handle(
            GetAllModulesWithPermissionsQuery request,
            CancellationToken cancellationToken)
        {
            var modules = await _repository.GetAllWithPermissionsAsync();

            var moduleDtos = modules
                .Select(m => new ModulePermissionsDto
                {
                    Id = m.Id,
                    Module = m.Module,
                    Description = m.Description,
                    Permissions = m.Permissions
                        .Select(p => new PermissionDto
                        {
                            Id = p.Id,
                            Code = p.Code.ToString(),
                            Description = p.Description
                        })
                        .ToList()
                })
                .ToList();

            var message = moduleDtos.Any()
                ? "Lista de módulos y permisos"
                : "No existen módulos registrados";

            return new ApiResult<List<ModulePermissionsDto>>(200, moduleDtos, message);
        }
    }
}
