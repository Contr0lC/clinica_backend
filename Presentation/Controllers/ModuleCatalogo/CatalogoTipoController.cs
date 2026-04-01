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
    public class CatalogoTipoController : ControllerBase
    {
        private readonly CatalogoAppService _catalogo; 

        public CatalogoTipoController(CatalogoAppService catalogo)
        {
            _catalogo = catalogo;
        }

        [HttpPost]
        public async Task<ActionResult<ApiResult>> Create([FromBody] CreateTipoModel model)
        {
            return Ok(await _catalogo.CreateTipoAsync(model));
        }

        [HttpPut]
        public async Task<ActionResult<ApiResult>> Update([FromBody] UpdateTipoModel model)
        {
            return Ok(await _catalogo.UpdateTipoAsync(model));
        }

        [HttpDelete("{id:long}")]
        public async Task<ActionResult<ApiResult>> Delete(long id)
        {
            return Ok(await _catalogo.DeleteTipoAsync(id));
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<ApiResult<TipoDto>>> GetById(long id)
        {
            return Ok(await _catalogo.GetTipoByIdAsync(id));
        }

        [HttpGet]
        public async Task<ActionResult<ApiResult<PagedResult<TipoDto>>>> GetPaged()
        {
            return Ok(await _catalogo.GetTiposActivosAsync());
        }
    }
}
