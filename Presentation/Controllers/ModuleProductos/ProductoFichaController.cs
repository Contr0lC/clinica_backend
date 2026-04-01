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

        public ProductoFichaController(ProductoFichaAppService fichas)
        {
            _fichas = fichas;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateProductoFichaModel model)
        {
            return Ok(await _fichas.CreateAsync(model));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<ProductoFichaDto>>>> GetPaged([FromQuery] PagedRequest<TextSearchFilter> query)
        {
            return Ok(await _fichas.GetPagedAsync(query));
        }
    }
}
