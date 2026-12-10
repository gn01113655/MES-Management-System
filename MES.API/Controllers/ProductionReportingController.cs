using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers;

/// <summary>現場生產報工：建立作業報工、登錄良品與不良品、查詢及取消報工。</summary>
[ApiController]
[Route("api/production-reporting")]
[Produces("application/json")]
public class ProductionReportingController : ControllerBase
{
    private readonly ProductionReportingService _service;
    public ProductionReportingController(ProductionReportingService service) => _service = service;

    /// <summary>查詢生產報工清單，可依工單篩選。</summary>
    [Authorize(Policy = "Production.Report")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? workOrderId) => Ok(await _service.GetAllAsync(workOrderId));

    /// <summary>查詢單筆生產報工及不良原因明細。</summary>
    [Authorize(Policy = "Production.Report")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound(new { message = "找不到報工紀錄。" }) : Ok(result);
    }

    /// <summary>開始製程報工。工單製程站點必須已由製程管理功能啟動。</summary>
    [Authorize(Policy = "Production.Start")]
    [HttpPost("start")]
    public async Task<IActionResult> Start([FromBody] ProductionWorkReportStartDto dto)
    {
        var result = await _service.StartAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>完成報工並登錄良品、不良品及不良原因。</summary>
    [Authorize(Policy = "Production.Complete")]
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, [FromBody] ProductionWorkReportCompleteDto dto) => Ok(await _service.CompleteAsync(id, dto));

    /// <summary>取消尚未完成的報工，保留取消原因與歷史資料。</summary>
    [Authorize(Policy = "Production.Report")]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] ProductionWorkReportCancelDto dto) => Ok(await _service.CancelAsync(id, dto));
}
