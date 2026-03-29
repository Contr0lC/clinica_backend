using MediatR;
using Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.ModuleIdentity.Users.Queries.GetUsers;
using Application.ModuleIdentity.Users.Commands.CreateUser;
using Application.ModuleIdentity.Users.Commands.UpdateUser;
using Application.ModuleIdentity.Users.Commands.DeleteUser;
using Application.ModuleIdentity.Users.Queries.GetUserById;
using Application.ModuleIdentity.Users.Queries.ExportUsers;
using Application.ModuleIdentity.Users.Commands.DeleteUsers;
using Application.ModuleIdentity.Users.Commands.ReactivateUser;
using Application.ModuleIdentity.Users.Queries.GetInactiveUsers;
using Application.ModuleIdentity.Users.Commands.ReactivateUsers;

namespace Presentation.Controllers.ModuleIdentity
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create(
            [FromBody] CreateUserCommand command) 
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<UserDto>>>> GetAll([FromQuery] GetUsersQuery query)
        {
            var response = await _mediator.Send(query);
            return Ok(response);
        }

        [HttpGet("inactive")]
        public async Task<ActionResult<ApiResult<PagedResult<UserDto>>>> GetInactive([FromQuery] GetInactiveUsersQuery query)
        {
            var response = await _mediator.Send(query);
            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResult<UserDto>>> GetById(Guid id)
        {
            var response = await _mediator.Send(new GetUserByIdQuery { Id = id });
            return Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateUserCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPut("reactivate/{id:guid}")]
        public async Task<ActionResult<ApiResult>> Reactivate(Guid id)
        {
            var response = await _mediator.Send(new ReactivateUserCommand { Id = id });
            return Ok(response);
        }

        [HttpPut("reactivate-range")]
        public async Task<ActionResult<ApiResult>> ReactivateRange([FromBody] List<Guid> ids)
        {
            var response = await _mediator.Send(new ReactivateUsersCommand { Ids = ids });
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResult>> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteUserCommand { Id = id });
            return Ok(response);
        }

        [HttpDelete("range")]
        public async Task<ActionResult<ApiResult>> DeleteRange([FromBody] List<Guid> ids)
        {
            var response = await _mediator.Send(new DeleteUsersCommand { Ids = ids });
            return Ok(response);
        }

        [HttpPost("export")]
        public async Task<IActionResult> Export([FromBody] ExportUsersQuery query)
        {
            var bytes = await _mediator.Send(query);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "usuarios.xlsx");
        }
    }
}
