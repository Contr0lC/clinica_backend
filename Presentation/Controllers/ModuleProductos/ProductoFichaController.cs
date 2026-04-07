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
    public class ProductoFichaController : ControllerBase
    {
        private readonly ProductoFichaAppService _fichas;
        private readonly SolicitudAbastecimientoAppService _solicitudes;

        public ProductoFichaController(ProductoFichaAppService fichas, SolicitudAbastecimientoAppService solicitudes)
        {
            _fichas = fichas;
            _solicitudes = solicitudes;
        }

        [HttpGet("next-sequential/{categoriaId:long}")]
        public async Task<ActionResult<ApiResult<GetNextSequentialModel>>> GetNextSequential(long categoriaId)
        {
            return Ok(await _fichas.GetNextSequentialAsync(categoriaId));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult<ProductoFichaDto>>> Create([FromBody] CreateProductoFichaModel model)
        {
            return Ok(await _fichas.CreateAsync(model));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<ProductoFichaDto>>> GetById(long id)
        {
            return Ok(await _fichas.GetByIdAsync(id));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<ProductoFichaDto>>>> GetPaged([FromQuery] PagedRequest<TextSearchFilter> query)
        {
            return Ok(await _fichas.GetPagedAsync(query));
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateProductoFichaModel model)
        {
            return Ok(await _fichas.UpdateAsync(model));
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            return Ok(await _fichas.DeleteAsync(id));
        }

        [HttpGet("bajo-stock")]
        public async Task<ActionResult<ApiResult<List<ProductoFichaDto>>>> GetBajoStock([FromQuery] int umbral = 10)
        {
            return Ok(await _fichas.GetBajoStockAsync(umbral));
        }

        [HttpPost("{id:long}/lotes")]
        public async Task<ActionResult<ApiResult<ProductoFichaDto>>> AddLote(long id, [FromBody] AddProductoFichaLoteModel model)
        {
            model.ProductoFichaId = id;
            return Ok(await _fichas.AddLoteAsync(id, model));
        }

        [HttpGet("solicitudes-abastecimiento")]
        public async Task<ActionResult<ApiResult<List<SolicitudAbastecimientoDto>>>> GetSolicitudesAbastecimiento()
        {
            return Ok(await _solicitudes.GetAllAsync());
        }

        [HttpPost("solicitudes-abastecimiento")]
        public async Task<ActionResult<ApiResult<SolicitudAbastecimientoDto>>> CreateSolicitudAbastecimiento(
            [FromBody] CreateSolicitudAbastecimientoModel model)
        {
            return Ok(await _solicitudes.CreateAsync(model));
        }

        [HttpGet("{id:long}/historico-ingresos-abastecimiento")]
        public async Task<ActionResult<ApiResult<List<FichaAbastecimientoIngresoHistoricoDto>>>> GetHistoricoIngresosAbastecimiento(long id)
        {
            return Ok(await _fichas.GetHistoricoIngresosAbastecimientoAsync(id));
        }
    }
}
