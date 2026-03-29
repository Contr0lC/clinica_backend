using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Users.Repositories;

namespace Application.ModuleIdentity.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ApiResult>
    {
        private readonly IUserRepository _repository;

        public UpdateUserCommandHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id);

            if (user is null)
                throw new NotFoundException("Usuario");

            if (request.Email is not null && request.Email != user.Email.Value)
            {
                var existingUserByEmail = await _repository.GetByEmailAsync(request.Email);
                
                if (existingUserByEmail != null && existingUserByEmail.Id != user.Id)
                    throw new UniqueConstraintViolationException("email");
            }

            user.Update(
                firstName: request.FirstName,
                lastName: request.LastName,
                email: request.Email,
                phone: request.Phone
            );

            if (request.RoleIds is not null)
            {
                user.ClearRoles();

                foreach (var roleId in request.RoleIds)
                {
                    user.AssignRole(roleId);
                }
            }

            await _repository.UpdateAsync(user);

            return new ApiResult(200, "Usuario actualizado correctamente.");
        }
    }
}
