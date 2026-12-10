using Microsoft.AspNetCore.Authorization;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers;

[ApiController]
[Route("api/equipment-analysis")]
public class EquipmentAnalysisController : ControllerBase
{
    private readonly EquipmentAnalysisService _service;
    public EquipmentAnalysisController(EquipmentAnalysisService service) => _service = service;

    [Authorize(Policy = "Reports.Equipment.View")]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate, [FromQuery] string? equipmentCode)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        if (end < start) return BadRequest(new { message = "結束日期不可早於開始日期。" });
        if ((end - start).TotalDays > 366) return BadRequest(new { message = "日期區間不可超過 366 天。" });
        return Ok(await _service.GetAsync(start, end, equipmentCode));
    }
}
