using MediatR;
using Shared.Responses;

namespace Application.ModuleIdentity.Authentication.Commands.ForgotPassword
{
    public class ForgotPasswordCommand : IRequest<ApiResult>
    {
        public string? Identification { get; set; }
    }
}
