using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Roles.Models;
using Domain.ModuleIdentity.Roles.Repositories;

namespace Application.ModuleIdentity.Roles.Commands.CreateRole
{
    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, ApiResult>
    {
        private readonly IRoleRepository _repository;

        public CreateRoleCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.GetByNameAsync(request.Name!) != null)
                throw new UniqueConstraintViolationException("nombre");

            var role = Role.Create(request.Name!);
            await _repository.AddAsync(role);
            return new ApiResult(201, "Rol creado exitosamente.");
        }
    }
}
