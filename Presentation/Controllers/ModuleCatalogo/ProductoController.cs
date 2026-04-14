using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Application.ModuleCatalogo.Models;
using Application.ModuleCatalogo.Services;

namespace Presentation.Controllers.ModuleProductos
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoAppService _productos;

        public ProductoController(ProductoAppService productos)
        {
            _productos = productos;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateProductoModel model)
        {
            return Ok(await _productos.CreateAsync(model));
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateProductoModel model)
        {
            return Ok(await _productos.UpdateAsync(model));
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            return Ok(await _productos.DeleteAsync(id));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<ProductoDto>>> GetById(long id)
        {
            return Ok(await _productos.GetByIdAsync(id));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<ProductoDto>>>> GetAll()
        {
            return Ok(await _productos.GetAllAsync());
        }

        [HttpGet("paged")]
        public async Task<ActionResult<ApiResult<PagedResult<ProductoDto>>>> GetPaged([FromQuery] PagedRequest<TextSearchFilter> query)
        {
            return Ok(await _productos.GetPagedAsync(query));
        }
    }
}
