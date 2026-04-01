using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Application.ModuleProveedor.Models;
using Application.ModuleProveedor.Services;

namespace Presentation.Controllers.ModuleProveedor
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        private readonly ProveedorAppService _proveedores;

        public ProveedorController(ProveedorAppService proveedores)
        {
            _proveedores = proveedores;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateProveedorModel model)
        {
            return Ok(await _proveedores.CreateAsync(model));
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateProveedorModel model)
        {
            return Ok(await _proveedores.UpdateAsync(model));
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            return Ok(await _proveedores.DeleteAsync(id));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<ProveedorDto>>> GetById(long id)
        {
            return Ok(await _proveedores.GetByIdAsync(id));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<ProveedorDto>>>> GetPaged([FromQuery] PagedRequest<TextSearchFilter> query)
        {
            return Ok(await _proveedores.GetPagedAsync(query));
        }
    }
}
