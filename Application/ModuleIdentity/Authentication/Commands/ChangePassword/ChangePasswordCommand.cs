using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Authentication.Commands.ChangePassword
{
    public class ChangePasswordCommand : IRequest<ApiResult>
    {
        public Guid UserId { get; set; }

        public string? CurrentPassword { get; set; }

        public string? NewPassword { get; set; }
    }
}
