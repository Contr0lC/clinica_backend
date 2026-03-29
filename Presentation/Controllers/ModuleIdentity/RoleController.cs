using MediatR;
using Shared.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Application.ModuleIdentity.Roles.Queries.GetRoles;
using Application.ModuleIdentity.Roles.Commands.UpdateRole;
using Application.ModuleIdentity.Roles.Commands.DeleteRole;
using Application.ModuleIdentity.Roles.Commands.CreateRole;
using Application.ModuleIdentity.Roles.Queries.GetUserPermissions;
using Application.ModuleIdentity.Roles.Queries.GetRolePermissions;
using Application.ModuleIdentity.Roles.Commands.AssignPermissionsToRole;
using Application.ModuleIdentity.Roles.Queries.GetAllModulesWithPermissions;

namespace Presentation.Controllers.ModuleIdentity
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateRoleCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<RoleDto>>>> GetAll()
        {
            var response = await _mediator.Send(new GetRolesQuery());
            return Ok(response);
        }

        [HttpGet("modules-permissions")]
        public async Task<ActionResult<ApiResult<List<ModulePermissionsDto>>>> GetModulesWithPermissions()
        {
            var response = await _mediator.Send(new GetAllModulesWithPermissionsQuery());

            return Ok(response);
        }

        [HttpGet("user-permissions")]
        public async Task<ActionResult<ApiResult<List<PermissionDto>>>> GetUserPermissions()
        {
            var response = await _mediator.Send(new GetUserPermissionsQuery());
            return Ok(response);
        }

        [HttpGet("role-permissions")]
        public async Task<ActionResult<ApiResult<List<PermissionDto>>>> GetRolePermissions([FromQuery] Guid roleId)
        {
            var response = await _mediator.Send(new GetRolePermissionsQuery { RoleId = roleId });
            return Ok(response);
        }

        [HttpPost("permissions")]
        public async Task<ActionResult<ApiResult>> AssignPermissions([FromBody] AssignPermissionsToRoleCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateRoleCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ApiResult>> Delete(Guid id)
        {
            var command = new DeleteRoleCommand { Id = id };
            var response = await _mediator.Send(command);
            return Ok(response);
        }
    }
}
