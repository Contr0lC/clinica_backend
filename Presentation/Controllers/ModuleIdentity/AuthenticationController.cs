using Microsoft.AspNetCore.Mvc;
using Application.Common.Responses;
using Application.ModuleIdentity.Models;
using Application.ModuleIdentity.Services;

namespace Presentation.Controllers.ModuleIdentity
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthenticationAppService _auth;

        public AuthenticationController(AuthenticationAppService auth)
        {
            _auth = auth;
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResult<string>>> Login([FromBody] LoginModel model)
        {
            var response = await _auth.LoginAsync(model);
            return Ok(response);
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<ApiResult<string>>> ForgotPassword([FromBody] ForgotPasswordModel model)
        {
            var response = await _auth.ForgotPasswordAsync(model);
            return Ok(response);
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<ApiResult>> ResetPassword([FromBody] ResetPasswordModel model)
        {
            var response = await _auth.ResetPasswordAsync(model);
            return Ok(response);
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<ApiResult>> ChangePassword([FromBody] ChangePasswordModel model)
        {
            var response = await _auth.ChangePasswordAsync(model);
            return Ok(response);
        }
    }
}
