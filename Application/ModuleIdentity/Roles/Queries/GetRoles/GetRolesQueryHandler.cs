using MediatR;
using Shared.Responses;
using Domain.ModuleIdentity.Roles.Repositories;

namespace Application.ModuleIdentity.Roles.Queries.GetRoles
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, ApiResult<List<RoleDto>>>
    {
        private readonly IRoleRepository _repository;

        public GetRolesQueryHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult<List<RoleDto>>> Handle(GetRolesQuery request, CancellationToken cancellationToken)
        {
            var roles = await _repository.GetAllAsync();

            var roleDtos = roles
                .Select(r => new RoleDto { Id = r.Id, Name = r.Name })
                .ToList();

            var message = roleDtos.Any()
                ? "Lista de roles"
                : "Aún no hay roles registrados";

            return new ApiResult<List<RoleDto>>(200, roleDtos, message);
        }
    }
}
