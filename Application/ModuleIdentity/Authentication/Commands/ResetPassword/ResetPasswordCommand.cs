using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Authentication.Commands.ResetPassword
{
    public class ResetPasswordCommand : IRequest<ApiResult>
    {
        public string? Token { get; set; }

        public string? NewPassword { get; set; }
    }
}

