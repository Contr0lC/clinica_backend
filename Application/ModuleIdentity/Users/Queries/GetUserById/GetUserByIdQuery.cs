using MediatR;
using Shared.Responses;
using Application.ModuleIdentity.Users.Queries.GetUsers;

namespace Application.ModuleIdentity.Users.Queries.GetUserById
{
    public class GetUserByIdQuery : IRequest<ApiResult<UserDto>>
    {
        public Guid Id { get; set; }
    }
}
