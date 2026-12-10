using Microsoft.AspNetCore.Authorization;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers;

[ApiController]
[Route("api/inventory-analysis")]
[Produces("application/json")]
public class InventoryAnalysisController : ControllerBase
{
    private readonly InventoryAnalysisService _service;
    public InventoryAnalysisController(InventoryAnalysisService service) => _service = service;

    [Authorize(Policy = "Reports.Inventory.View")]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        if (start > end) return BadRequest(new { message = "開始日期不可晚於結束日期。" });
        if ((end - start).TotalDays > 366) return BadRequest(new { message = "查詢區間不可超過 366 天。" });
        return Ok(await _service.GetAsync(start, end));
    }
}
