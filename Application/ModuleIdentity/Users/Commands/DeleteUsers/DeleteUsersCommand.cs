using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Commands.DeleteUsers
{
    public class DeleteUsersCommand : IRequest<ApiResult>
    {
        public List<Guid> Ids { get; set; } = [];
    }
}