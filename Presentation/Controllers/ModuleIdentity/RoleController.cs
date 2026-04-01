using Microsoft.AspNetCore.Mvc;
using Application.Common.Responses;
using Application.ModuleIdentity.Models;
using Microsoft.AspNetCore.Authorization;
using Application.ModuleIdentity.Services;

namespace Presentation.Controllers.ModuleIdentity
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleAppService _roles;

        public RoleController(RoleAppService roles)
        {
            _roles = roles;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateRoleModel model)
        {
            var response = await _roles.CreateAsync(model);
            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<RoleDto>>>> GetAll()
        {
            var response = await _roles.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("modules-permissions")]
        public async Task<ActionResult<ApiResult<List<ModulePermissionsDto>>>> GetModulesWithPermissions()
        {
            var response = await _roles.GetModulesWithPermissionsAsync();
            return Ok(response);
        }

        [HttpGet("user-permissions")]
        public async Task<ActionResult<ApiResult<List<PermissionDto>>>> GetUserPermissions()
        {
            var response = await _roles.GetUserPermissionsAsync();
            return Ok(response);
        }

        [HttpGet("role-permissions")]
        public async Task<ActionResult<ApiResult<List<PermissionDto>>>> GetRolePermissions([FromQuery] long roleId)
        {
            var response = await _roles.GetRolePermissionsAsync(roleId);
            return Ok(response);
        }

        [HttpPost("permissions")]
        public async Task<ActionResult<ApiResult>> AssignPermissions([FromBody] AssignPermissionsToRoleModel model)
        {
            var response = await _roles.AssignPermissionsAsync(model);
            return Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateRoleModel model)
        {
            var response = await _roles.UpdateAsync(model);
            return Ok(response);
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            var response = await _roles.DeleteAsync(id);
            return Ok(response);
        }
    }
}
