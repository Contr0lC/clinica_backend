using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Commands.ReactivateUsers
{
    public class ReactivateUsersCommand : IRequest<ApiResult>
    {
        public List<Guid> Ids { get; set; } = [];
    }
}