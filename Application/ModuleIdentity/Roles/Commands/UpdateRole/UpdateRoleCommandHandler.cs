using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Roles.Repositories;

namespace Application.ModuleIdentity.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, ApiResult>
    {
        private readonly IRoleRepository _repository;

        public UpdateRoleCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _repository.GetByIdAsync(request.Id);
            if (role == null)
                throw new NotFoundException("Rol");

            var existingRole = await _repository.GetByNameAsync(request.Name!);
            if (existingRole != null && existingRole.Id != request.Id)
                throw new UniqueConstraintViolationException("nombre");

            role.Update(request.Name!);
            await _repository.UpdateAsync(role);
            return new ApiResult(200, "Rol actualizado exitosamente.");
        }
    }
}