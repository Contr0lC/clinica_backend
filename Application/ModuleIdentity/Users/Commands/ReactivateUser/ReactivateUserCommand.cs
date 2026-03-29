using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Users.Commands.ReactivateUser
{
    public class ReactivateUserCommand : IRequest<ApiResult>
    {
        public Guid Id { get; set; }
    }
}