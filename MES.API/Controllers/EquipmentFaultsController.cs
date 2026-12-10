using Microsoft.AspNetCore.Authorization;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Controllers;

[ApiController]
[Route("api/equipment-faults")]
public class EquipmentFaultsController : ControllerBase
{
    private readonly MESDbContext _db;
    public EquipmentFaultsController(MESDbContext db) => _db = db;

    [Authorize(Policy = "Equipment.View")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? equipmentCode, [FromQuery] string? status)
    {
        var q = _db.EquipmentFaults.AsNoTracking().Include(x => x.Equipment).AsQueryable();
        if (!string.IsNullOrWhiteSpace(equipmentCode)) q = q.Where(x => x.EquipmentCode == equipmentCode);
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
        var rows = await q.OrderByDescending(x => x.ReportedAt).ToListAsync();
        return Ok(rows.Select(ToDto));
    }

    [Authorize(Policy = "Equipment.View")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await _db.EquipmentFaults.AsNoTracking().Include(a => a.Equipment).FirstOrDefaultAsync(a => a.Id == id);
        return x == null ? NotFound(new { message = "找不到設備故障紀錄。" }) : Ok(ToDto(x));
    }

    [Authorize(Policy = "Equipment.Fault.Manage")]
    [HttpPost]
    public async Task<IActionResult> Create(EquipmentFaultCreateDto dto)
    {
        var equipment = await _db.Equipments.FirstOrDefaultAsync(x => x.EquipmentCode == dto.EquipmentCode);
        if (equipment == null) return BadRequest(new { message = "設備不存在。" });
        if (equipment.Status == "Disabled") return Conflict(new { message = "設備已停用，不能建立故障通報。" });
        if (equipment.Status != "Idle") return Conflict(new { message = "設備目前不是閒置狀態，請先確認設備狀態。" });
        var activeDispatch = await _db.WorkOrderDispatches.AnyAsync(d => d.EquipmentCode == dto.EquipmentCode && (d.Status == "已派工" || d.Status == "執行中"));
        if (activeDispatch) return Conflict(new { message = "設備仍有有效派工，請先完成或取消派工，再建立故障通報。" });
        var fault = new EquipmentFault
        {
            FaultNo = $"EF{Guid.NewGuid():N}"[..20], EquipmentCode = dto.EquipmentCode,
            FaultCategory = dto.FaultCategory.Trim(), Severity = dto.Severity.Trim(), Description = dto.Description.Trim(),
            ReportedBy = dto.ReportedBy.Trim(), Status = "待處理"
        };
        _db.EquipmentFaults.Add(fault);
        equipment.Status = "Maintenance"; equipment.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        await _db.Entry(fault).Reference(x => x.Equipment).LoadAsync();
        return CreatedAtAction(nameof(GetById), new { id = fault.Id }, ToDto(fault));
    }

    [Authorize(Policy = "Equipment.Fault.Manage")]
    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> StartRepair(int id, EquipmentFaultStartDto dto)
    {
        var x = await _db.EquipmentFaults.Include(a => a.Equipment).FirstOrDefaultAsync(a => a.Id == id);
        if (x == null) return NotFound(new { message = "找不到設備故障紀錄。" });
        if (x.Status != "待處理") return Conflict(new { message = "只有待處理的故障可以開始維修。" });
        if (x.Equipment.Status == "Disabled") return Conflict(new { message = "設備已停用，不能開始維修。" });
        var activeDispatch = await _db.WorkOrderDispatches.AnyAsync(d => d.EquipmentCode == x.EquipmentCode && (d.Status == "已派工" || d.Status == "執行中"));
        if (activeDispatch) return Conflict(new { message = "設備仍有有效派工，不能開始維修。" });
        x.Status = "維修中"; x.AssignedTo = dto.AssignedTo.Trim(); x.RepairStartedAt = DateTime.Now;
        x.Equipment.Status = "Maintenance"; x.Equipment.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return Ok(ToDto(x));
    }

    [Authorize(Policy = "Equipment.Fault.Manage")]
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> CompleteRepair(int id, EquipmentFaultCompleteDto dto)
    {
        var x = await _db.EquipmentFaults.Include(a => a.Equipment).FirstOrDefaultAsync(a => a.Id == id);
        if (x == null) return NotFound(new { message = "找不到設備故障紀錄。" });
        if (x.Status != "維修中") return Conflict(new { message = "只有維修中的故障可以結案。" });
        x.Status = "已完成"; x.RepairedAt = DateTime.Now; x.RootCause = dto.RootCause?.Trim();
        x.RepairAction = dto.RepairAction.Trim(); x.DowntimeMinutes = dto.DowntimeMinutes; x.RepairCost = dto.RepairCost;
        x.ClosedBy = dto.ClosedBy.Trim(); x.Equipment.Status = "Idle"; x.Equipment.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return Ok(new { fault = ToDto(x), message = "故障維修已完成，設備已恢復閒置。" });
    }

    [Authorize(Policy = "Equipment.Fault.Manage")]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var x = await _db.EquipmentFaults.Include(a => a.Equipment).FirstOrDefaultAsync(a => a.Id == id);
        if (x == null) return NotFound(new { message = "找不到設備故障紀錄。" });
        if (x.Status != "待處理") return Conflict(new { message = "只有待處理的故障可以取消。" });
        x.Status = "已取消"; x.Equipment.Status = "Idle"; x.Equipment.UpdatedAt = DateTime.Now; await _db.SaveChangesAsync();
        return Ok(new { message = "故障通報已取消。" });
    }

    private static EquipmentFaultDto ToDto(EquipmentFault x) => new()
    {
        Id=x.Id, FaultNo=x.FaultNo, EquipmentCode=x.EquipmentCode, EquipmentName=x.Equipment?.EquipmentName,
        FaultCategory=x.FaultCategory, Severity=x.Severity, Description=x.Description, ReportedBy=x.ReportedBy,
        ReportedAt=x.ReportedAt, Status=x.Status, AssignedTo=x.AssignedTo, RepairStartedAt=x.RepairStartedAt,
        RepairedAt=x.RepairedAt, RootCause=x.RootCause, RepairAction=x.RepairAction,
        DowntimeMinutes=x.DowntimeMinutes, RepairCost=x.RepairCost, ClosedBy=x.ClosedBy
    };
}
