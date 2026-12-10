
using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductionController : ControllerBase
    {
        private readonly IProductionService _productionService;

        public ProductionController(IProductionService productionService)
        {
            _productionService = productionService;
        }

        // 新增生產報工
        [Authorize(Policy = "Production.Report")]
        [HttpPost("reports")]
        public async Task<IActionResult> CreateProductionReport(
            ProductionReportCreateDto dto)
        {
            var result = await _productionService.CreateProductionReport(dto);

            return CreatedAtAction(
                nameof(GetProductionReport),
                new { id = result.Id },
                result
            );
        }

        // 查詢所有生產報工
        [Authorize(Policy = "Production.Report")]
        [HttpGet("reports")]
        public async Task<IActionResult> GetProductionReports()
        {
            var result = await _productionService.GetAllProductionReports();

            return Ok(result);
        }

        // 查詢單筆生產報工
        [Authorize(Policy = "Production.Report")]
        [HttpGet("reports/{id}")]
        public async Task<IActionResult> GetProductionReport(int id)
        {
            var result = await _productionService.GetProductionReportById(id);

            if (result == null)
                return NotFound("找不到生產報工紀錄");

            return Ok(result);
        }

        // 新增完工紀錄
        [Authorize(Policy = "Production.Complete")]
        [HttpPost("completions")]
        public async Task<IActionResult> CreateProductionCompletion(
            ProductionCompletionCreateDto dto)
        {
            var result = await _productionService.CreateProductionCompletion(dto);

            return Ok(result);
        }

        // 查詢指定報工的完工紀錄
        [Authorize(Policy = "Production.Report")]
        [HttpGet("reports/{id}/completions")]
        public async Task<IActionResult> GetCompletionsByReportId(int id)
        {
            var result = await _productionService.GetCompletionsByReportId(id);

            return Ok(result);
        }
    }
}
