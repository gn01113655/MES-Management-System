using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers;

/// <summary>工單派工管理。</summary>
[ApiController]
[Route("api/work-order-dispatches")]
[Produces("application/json")]
public class WorkOrderDispatchController : ControllerBase
{
    private readonly WorkOrderDispatchService _service;
    public WorkOrderDispatchController(WorkOrderDispatchService service) => _service = service;

    /// <summary>查詢派工清單，可依工單識別碼篩選。</summary>
    [Authorize(Policy = "WorkOrders.View")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? workOrderId) => Ok(await _service.GetAllAsync(workOrderId));

    /// <summary>查詢單筆派工明細。</summary>
    [Authorize(Policy = "WorkOrders.View")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound(new { message = "找不到派工紀錄。" }) : Ok(result);
    }

    /// <summary>建立工單製程派工。</summary>
    [Authorize(Policy = "Production.Dispatch")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] WorkOrderDispatchCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>開始派工並同步啟動工單製程站點。</summary>
    [Authorize(Policy = "Production.Start")]
    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id) => Ok(await _service.StartAsync(id));

    /// <summary>完成派工並同步完成工單製程站點；必須先有完成的生產報工。</summary>
    [Authorize(Policy = "Production.Complete")]
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id) => Ok(await _service.CompleteAsync(id));

    /// <summary>取消尚未開工的派工，保留取消歷程。</summary>
    [Authorize(Policy = "Production.Dispatch")]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromBody] WorkOrderDispatchCancelDto dto) => Ok(await _service.CancelAsync(id, dto));
}
