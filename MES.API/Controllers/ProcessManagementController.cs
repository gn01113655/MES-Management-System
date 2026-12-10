using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers;

[ApiController]
[Route("api/process-management")]
public class ProcessManagementController : ControllerBase
{
    private readonly ProcessManagementService _service;
    public ProcessManagementController(ProcessManagementService service) => _service = service;

    [Authorize(Policy = "Processes.Manage")]
    [HttpGet("workstations")] public async Task<IActionResult> GetWorkstations() => Ok(await _service.GetWorkstationsAsync());
    [Authorize(Policy = "Processes.Manage")]
    [HttpPost("workstations")] public async Task<IActionResult> CreateWorkstation([FromBody] WorkstationDto dto) => Ok(await _service.SaveWorkstationAsync(dto, true));
    [Authorize(Policy = "Processes.Manage")]
    [HttpPut("workstations/{code}")] public async Task<IActionResult> UpdateWorkstation(string code, [FromBody] WorkstationDto dto) { dto.WorkstationCode=code; return Ok(await _service.SaveWorkstationAsync(dto, false)); }

    [Authorize(Policy = "Processes.Manage")]
    [HttpGet("processes")] public async Task<IActionResult> GetProcesses() => Ok(await _service.GetProcessesAsync());
    [Authorize(Policy = "Processes.Manage")]
    [HttpPost("processes")] public async Task<IActionResult> CreateProcess([FromBody] ProcessDto dto) => Ok(await _service.SaveProcessAsync(dto, true));
    [Authorize(Policy = "Processes.Manage")]
    [HttpPut("processes/{code}")] public async Task<IActionResult> UpdateProcess(string code, [FromBody] ProcessDto dto) { dto.ProcessCode=code; return Ok(await _service.SaveProcessAsync(dto, false)); }

    [Authorize(Policy = "Processes.Manage")]
    [HttpGet("routings")] public async Task<IActionResult> GetRoutings([FromQuery] string? productCode) => Ok(await _service.GetRoutingsAsync(productCode));
    [Authorize(Policy = "Processes.Manage")]
    [HttpPost("routings")] public async Task<IActionResult> CreateRouting([FromBody] ProductRoutingSaveDto dto) => Ok(await _service.CreateRoutingVersionAsync(dto));
    [Authorize(Policy = "Processes.Manage")]
    [HttpPost("routings/{id:int}/deactivate")] public async Task<IActionResult> DeactivateRouting(int id) { await _service.DeactivateRoutingAsync(id); return NoContent(); }
}
