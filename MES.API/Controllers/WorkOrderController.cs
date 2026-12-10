using MES.API.DTOs;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace MES.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkOrderController : ControllerBase
{
    private readonly WorkOrderService _service;
    public WorkOrderController(WorkOrderService service) => _service = service;

    [HttpGet]
    [Authorize(Policy = "WorkOrders.View")]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    [Authorize(Policy = "WorkOrders.View")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "WorkOrders.Create")]
    public async Task<IActionResult> Create([FromBody] WorkOrderCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>修改尚未開工、未領料且尚未派工的工單。</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "WorkOrders.Update")]
    public async Task<IActionResult> Update(int id, [FromBody] WorkOrderUpdateDto dto) =>
        Ok(await _service.UpdateAsync(id, dto));

    [HttpPost("{id:int}/issue")]
    [Authorize(Policy = "Production.Dispatch")]
    public async Task<IActionResult> Issue(int id, [FromBody] WorkOrderQuantityDto dto) =>
        Ok(await _service.IssueAsync(id, dto));

    [HttpPost("{id:int}/consume")]
    [Authorize(Policy = "Production.Report")]
    public async Task<IActionResult> Consume(int id, [FromBody] WorkOrderQuantityDto dto) =>
        Ok(await _service.ConsumeAsync(id, dto));

    [HttpPost("{id:int}/complete")]
    [Authorize(Policy = "Production.Complete")]
    public async Task<IActionResult> Complete(int id, [FromBody] WorkOrderCompletionDto dto) =>
        Ok(await _service.CompleteAsync(id, dto));

    [HttpPost("{id:int}/cancel")]
    [Authorize(Policy = "WorkOrders.Cancel")]
    public async Task<IActionResult> Cancel(int id) =>
        Ok(await _service.CancelAsync(id));

    [HttpPost("{workOrderId:int}/routing-steps/{stepId:int}/start")]
    [Authorize(Policy = "Production.Start")]
    public async Task<IActionResult> StartRoutingStep(int workOrderId, int stepId) =>
        Ok(await _service.StartRoutingStepAsync(workOrderId, stepId));

    [HttpPost("{workOrderId:int}/routing-steps/{stepId:int}/complete")]
    [Authorize(Policy = "Production.Complete")]
    public async Task<IActionResult> CompleteRoutingStep(int workOrderId, int stepId) =>
        Ok(await _service.CompleteRoutingStepAsync(workOrderId, stepId));
}
