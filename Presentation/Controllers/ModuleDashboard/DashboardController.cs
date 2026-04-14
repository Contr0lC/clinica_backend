using Application.Common.Responses;
using Application.ModuleDashboard.Models;
using Application.ModuleDashboard.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers.ModuleDashboard
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardAppService _dashboardAppService;

        public DashboardController(IDashboardAppService dashboardAppService)
        {
            _dashboardAppService = dashboardAppService;
        }

        [HttpGet("resumen")]
        public async Task<ActionResult<ApiResult<DashboardResumenDto>>> GetResumen()
        {
            var result = await _dashboardAppService.GetResumenAsync();
            return Ok(new ApiResult<DashboardResumenDto>(200, result, "Resumen obtenido exitosamente"));
        }
    }
}
