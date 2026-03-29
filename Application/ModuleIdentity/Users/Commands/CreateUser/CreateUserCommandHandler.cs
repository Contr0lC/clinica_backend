using Domain.ModuleIdentity.Roles.Repositories;
using Domain.ModuleIdentity.Users.Models;
using Domain.ModuleIdentity.Users.Repositories;
using Domain.Shared.Exceptions;
using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ApiResult>
    {
        private readonly IUserRepository _repository;
        private readonly IRoleRepository _roleRepository;

        public CreateUserCommandHandler(
            IUserRepository repository,
            IRoleRepository roleRepository )
        {
            _repository = repository;
            _roleRepository = roleRepository;
        }

        public async Task<ApiResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var existingUserByEmail = await _repository.GetByEmailAsync(request.Email ?? "");
            if (existingUserByEmail != null)
                throw new UniqueConstraintViolationException("email");

            var existingUserByIdentification = await _repository.GetByIdentificationAsync(request.Identification ?? "");
            if (existingUserByIdentification != null)
                throw new UniqueConstraintViolationException("identificación");

            var rolesExist = true;
            var notFoundRoles = new List<Guid>();

            foreach (var roleId in request.RoleIds)
            {
                var role = await _roleRepository.GetByIdAsync(roleId);
                if (role == null)
                {
                    rolesExist = false;
                    notFoundRoles.Add(roleId);
                }
            }

            if (!rolesExist)
                throw new NotFoundException("Uno o más roles");

            var user = User.Create(
                id: null,
                identification: request.Identification ?? "",
                firstName: request.FirstName ?? "",
                lastName: request.LastName ?? "",
                email: request.Email ?? "",
                phone: request.Phone ?? ""
            );

            foreach (var roleId in request.RoleIds)
            {
                user.AssignRole(roleId);
            }

            await _repository.AddAsync(user);

            return new ApiResult(201, "Usuario creado exitosamente.");
        }
    }
}
