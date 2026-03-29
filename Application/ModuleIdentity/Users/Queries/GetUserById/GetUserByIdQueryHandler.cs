using MediatR;
using Shared.Responses;
using Domain.Shared.Exceptions;
using Domain.ModuleIdentity.Users.Repositories;
using Application.ModuleIdentity.Users.Queries.GetUsers;
using Application.ModuleIdentity.Roles.Queries.GetRoles;

namespace Application.ModuleIdentity.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, ApiResult<UserDto>>
    {
        private readonly IUserRepository _repository;

        public GetUserByIdQueryHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIdAsync(request.Id);

            if (user is null)
                throw new NotFoundException("Usuario");

            var dto = new UserDto
            {
                Id = user.Id,
                Identification = user.Identification.Value,
                FirstName = user.FirstName.Value,
                LastName = user.LastName?.Value,
                Email = user.Email.Value,
                Phone = user.Phone?.Value,
                Roles = user.Roles != null
                    ? user.Roles.Select(r => new RoleDto
                    {
                        Id = r.Id,
                        Name = r.Name
                    }).ToArray()
                    : []
            };

            return new ApiResult<UserDto>(200, dto, "Detalle del usuario");
        }
    }
}
