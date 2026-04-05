using Microsoft.AspNetCore.Mvc;
using Application.Common.Models;
using Application.Common.Responses;
using Infrastructure.Common.Requests;
using Infrastructure.Common.Responses;
using Application.ModuleCatalogo.Models;
using Application.ModuleCatalogo.Services;

namespace Presentation.Controllers.ModuleCatalogo
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly CategoriaAppService _catalogo; 

        public CategoriaController(CategoriaAppService catalogo)
        {
            _catalogo = catalogo;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateCategoriaModel model)
        {
            return Ok(await _catalogo.CreateCategoriaAsync(model));
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateCategoriaModel model)
        {
            return Ok(await _catalogo.UpdateCategoriaAsync(model));
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            return Ok(await _catalogo.DeleteCategoriaAsync(id));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<CategoriaDto>>> GetById(long id)
        {
            return Ok(await _catalogo.GetCategoriaByIdAsync(id));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<List<CategoriaDto>>>> GetAll()
        {
            return Ok(await _catalogo.GetCategoriasActivosAsync());
        }

        [HttpGet("paged")]
        public async Task<ActionResult<ApiResult<PagedResult<CategoriaDto>>>> GetPaged([FromQuery] PagedRequest<TextSearchFilter> query)
        {
            return Ok(await _catalogo.GetPagedAsync(query));
        }
    }
}
