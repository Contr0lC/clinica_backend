using MediatR;
using Shared.Requests;
using Shared.Responses;
using Application.ModuleIdentity.Users.Queries.GetUsers;

namespace Application.ModuleIdentity.Users.Queries.GetInactiveUsers
{
    public class GetInactiveUsersQuery : PagedRequest<UserListFilter>, IRequest<ApiResult<PagedResult<UserDto>>> { }
}