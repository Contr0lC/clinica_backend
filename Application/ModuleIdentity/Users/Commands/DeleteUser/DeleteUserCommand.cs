using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<ApiResult>
    {
        public Guid Id { get; set; }
    }
}
