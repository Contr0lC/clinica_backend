using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Application.ModuleProductos.Models;
using Application.ModuleProductos.Services;

namespace Presentation.Controllers.ModuleProductos
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventarioController : ControllerBase
    {
        private readonly InventarioAppService _inventarios;

        public InventarioController(InventarioAppService inventarios)
        {
            _inventarios = inventarios;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<InventarioListItemDto>>>> GetPaged([FromQuery] PagedRequest<TextSearchFilter> query)
        {
            var repoRequest = new PagedRequest<string>
            {
                Page = query.Page,
                PageSize = query.PageSize,
                Filter = query.Filter?.Search?.Trim()
            };
            return Ok(await _inventarios.GetPagedAsync(repoRequest));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<InventarioDto>>> GetById(long id)
        {
            return Ok(await _inventarios.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<InventarioDto>>> Create([FromBody] CreateInventarioModel model)
        {
            return Ok(await _inventarios.CreateAsync(model));
        }

        [HttpPut("detalles/{detalleId:long}/conteo")]
        public async Task<ActionResult<ApiResult>> UpdateDetalleConteo(long detalleId, [FromBody] UpdateInventarioDetalleConteoModel model)
        {
            model.Id = detalleId;
            return Ok(await _inventarios.UpdateDetalleConteoAsync(detalleId, model));
        }

        [HttpPut("detalles/conteo-masivo")]
        public async Task<ActionResult<ApiResult>> UpdateDetallesConteoMasivo([FromBody] UpdateInventarioDetallesConteoMasivoModel model)
        {
            return Ok(await _inventarios.UpdateDetallesConteoMasivoAsync(model));
        }

        [HttpPut("{id:long}/cerrar")]
        public async Task<ActionResult<ApiResult>> CerrarInventario(long id)
        {
            return Ok(await _inventarios.CerrarInventarioAsync(id));
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            return Ok(await _inventarios.DeleteAsync(id));
        }
    }
}
