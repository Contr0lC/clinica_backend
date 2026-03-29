using MediatR;
using Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using Application.ModuleIdentity.Authentication.Commands.Login;
using Application.ModuleIdentity.Authentication.Commands.ResetPassword;
using Application.ModuleIdentity.Authentication.Commands.ChangePassword;
using Application.ModuleIdentity.Authentication.Commands.ForgotPassword;

namespace Presentation.Controllers.ModuleIdentity
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResult<string>>> Login([FromBody] LoginCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<ApiResult<string>>> PutPassword([FromBody] ForgotPasswordCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<ApiResult<string>>> PutPassword([FromBody] ResetPasswordCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<ApiResult>> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
    }
}
