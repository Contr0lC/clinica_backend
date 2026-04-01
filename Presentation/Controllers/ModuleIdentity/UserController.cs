using Microsoft.AspNetCore.Mvc;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Application.ModuleIdentity.Models;
using Application.ModuleIdentity.Services;

namespace Presentation.Controllers.ModuleIdentity
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserAppService _users;

        public UserController(UserAppService users)
        {
            _users = users;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateUserModel model)
        {
            var response = await _users.CreateAsync(model);
            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<UserDto>>>> GetAll([FromQuery] PagedRequest<UserListFilter> query)
        {
            var response = await _users.GetPagedAsync(query);
            return Ok(response);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<UserDto>>> GetById(long id)
        {
            var response = await _users.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateUserModel model)
        {
            var response = await _users.UpdateAsync(model);
            return Ok(response);
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            var response = await _users.DeleteAsync(id);
            return Ok(response);
        }
    }
}
