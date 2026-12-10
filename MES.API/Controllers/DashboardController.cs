
using Microsoft.AspNetCore.Authorization;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        // 查詢首頁儀表板統計資料
        [Authorize(Policy = "Dashboard.View")]
        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var result = await _dashboardService.GetDashboardSummary();

            return Ok(result);
        }
    }
}
