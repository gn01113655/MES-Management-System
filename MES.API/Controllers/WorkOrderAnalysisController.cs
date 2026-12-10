using Microsoft.AspNetCore.Authorization;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;
namespace MES.API.Controllers;
[ApiController]
[Route("api/work-order-analysis")]
public class WorkOrderAnalysisController : ControllerBase
{
    private readonly WorkOrderAnalysisService _service;
    public WorkOrderAnalysisController(WorkOrderAnalysisService service) => _service = service;
    [Authorize(Policy = "Reports.WorkOrder.View")]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var start = (startDate ?? DateTime.Today.AddDays(-30)).Date;
        var end = (endDate ?? DateTime.Today).Date;
        if (start > end) return BadRequest("開始日期不可晚於結束日期。");
        if ((end-start).TotalDays > 366) return BadRequest("查詢區間不可超過 366 天。");
        return Ok(await _service.GetAsync(start,end));
    }
}
