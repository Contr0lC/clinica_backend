using MediatR;
using Shared.Responses;
using Domain.ModuleIdentity.Users.Repositories;
using Application.ModuleIdentity.Users.Queries.GetUsers;
using Application.ModuleIdentity.Roles.Queries.GetRoles;

namespace Application.ModuleIdentity.Users.Queries.GetInactiveUsers
{
    public class GetInactiveUsersQueryHandler : IRequestHandler<GetInactiveUsersQuery, ApiResult<PagedResult<UserDto>>>
    {
        private readonly IUserRepository _repository;

        public GetInactiveUsersQueryHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApiResult<PagedResult<UserDto>>> Handle(GetInactiveUsersQuery request, CancellationToken cancellationToken)
        {
            var search = request.Filter?.Search?.Trim();
            var query = _repository.QueryInactive().ToList();

            if (!string.IsNullOrEmpty(search))
            {
                var term = search.ToLowerInvariant();
                query = query.Where(u =>
                    (u.Identification.Value?.ToLowerInvariant().Contains(term) ?? false) ||
                    (u.FirstName.Value?.ToLowerInvariant().Contains(term) ?? false) ||
                    (u.LastName?.Value?.ToLowerInvariant().Contains(term) ?? false))
                .ToList();
            }

            var total = query.Count;

            var users = query
                .OrderBy(u => u.LastName != null ? u.LastName.Value : null)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Identification = u.Identification.Value,
                    FirstName = u.FirstName.Value,
                    LastName = u.LastName != null ? u.LastName.Value : null,
                    Email = u.Email.Value,
                    Phone = u.Phone != null ? u.Phone.Value : null,
                    Roles = u.Roles != null
                        ? u.Roles.Select(r => new RoleDto
                        {
                            Id = r.Id,
                            Name = r.Name
                        }).ToArray()
                        : []
                })
                .ToList();

            var result = new PagedResult<UserDto>
            {
                Items = users,
                Total = total,
                Page = request.Page,
                PageSize = request.PageSize
            };

            var message = users.Any()
                ? "Lista de usuarios inactivos"
                : "No existen usuarios inactivos";

            return new ApiResult<PagedResult<UserDto>>(200, result, message);
        }
    }
}