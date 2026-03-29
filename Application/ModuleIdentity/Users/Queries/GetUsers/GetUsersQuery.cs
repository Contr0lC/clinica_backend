using MediatR;
using Shared.Requests;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Queries.GetUsers
{
    public class GetUsersQuery : PagedRequest<UserListFilter>, IRequest<ApiResult<PagedResult<UserDto>>> { }
}
