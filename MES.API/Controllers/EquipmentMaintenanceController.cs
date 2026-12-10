using Microsoft.AspNetCore.Authorization;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace MES.API.Controllers;
[ApiController]
[Route("api/equipment-maintenance")]
public class EquipmentMaintenanceController : ControllerBase
{
    private readonly MESDbContext _db;
    public EquipmentMaintenanceController(MESDbContext db) => _db = db;
    [Authorize(Policy = "Equipment.View")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? equipmentCode, [FromQuery] string? status)
    {
        var q = _db.EquipmentMaintenances.AsNoTracking().Include(x => x.Equipment).AsQueryable();
        if (!string.IsNullOrWhiteSpace(equipmentCode)) q = q.Where(x => x.EquipmentCode == equipmentCode);
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
        var rows = await q.OrderBy(x => x.PlannedDate).ToListAsync();
        return Ok(rows.Select(ToDto).ToList());
    }
    [Authorize(Policy = "Equipment.View")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) { var x=await _db.EquipmentMaintenances.AsNoTracking().Include(x=>x.Equipment).FirstOrDefaultAsync(x=>x.Id==id); return x==null?NotFound(new{message="找不到保養紀錄。"}):Ok(ToDto(x)); }
    [Authorize(Policy = "Equipment.Maintenance.Manage")]
    [HttpPost]
    public async Task<IActionResult> Create(EquipmentMaintenanceCreateDto dto)
    {
        var e=await _db.Equipments.FirstOrDefaultAsync(x=>x.EquipmentCode==dto.EquipmentCode); if(e==null)return BadRequest(new{message="設備不存在。"});
        if(e.Status=="Running")return Conflict(new{message="設備運轉中，不能安排保養。"});
        if(dto.PlannedDate==default)return BadRequest(new{message="請指定預計保養日期。"});
        var x=new EquipmentMaintenance{EquipmentCode=dto.EquipmentCode,MaintenanceName=dto.MaintenanceName.Trim(),MaintenanceType=dto.MaintenanceType,PlannedDate=dto.PlannedDate,IntervalDays=dto.IntervalDays,AssignedTo=dto.AssignedTo?.Trim(),Description=dto.Description?.Trim()};
        _db.EquipmentMaintenances.Add(x); await _db.SaveChangesAsync(); await _db.Entry(x).Reference(a=>a.Equipment).LoadAsync(); return CreatedAtAction(nameof(GetById),new{id=x.Id},ToDto(x));
    }
    [Authorize(Policy = "Equipment.Maintenance.Manage")]
    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id)
    {
        var x=await _db.EquipmentMaintenances.Include(a=>a.Equipment).FirstOrDefaultAsync(a=>a.Id==id); if(x==null)return NotFound(new{message="找不到保養紀錄。"});
        if(x.Status!="待保養")return Conflict(new{message="只有待保養紀錄可以開始。"});
        if(x.Equipment.Status=="Running" || await _db.WorkOrderDispatches.AnyAsync(d=>d.EquipmentCode==x.EquipmentCode&&(d.Status=="已派工"||d.Status=="執行中")))return Conflict(new{message="設備有有效派工或正在運轉，不能開始保養。"});
        x.Status="保養中"; x.StartedAt=DateTime.Now; x.Equipment.Status="Maintenance"; x.Equipment.UpdatedAt=DateTime.Now; await _db.SaveChangesAsync(); return Ok(ToDto(x));
    }
    [Authorize(Policy = "Equipment.Maintenance.Manage")]
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, EquipmentMaintenanceCompleteDto dto)
    {
        var x=await _db.EquipmentMaintenances.Include(a=>a.Equipment).FirstOrDefaultAsync(a=>a.Id==id); if(x==null)return NotFound(new{message="找不到保養紀錄。"});
        if(x.Status!="保養中")return Conflict(new{message="只有保養中的紀錄可以完成。"});
        x.Status="已完成"; x.CompletedAt=DateTime.Now; x.CompletedBy=dto.CompletedBy.Trim(); x.ResultRemark=dto.ResultRemark?.Trim(); x.Cost=dto.Cost; x.Equipment.Status="Idle"; x.Equipment.UpdatedAt=DateTime.Now;
        await _db.SaveChangesAsync();
        if(x.IntervalDays>0){var next=new EquipmentMaintenance{EquipmentCode=x.EquipmentCode,MaintenanceName=x.MaintenanceName,MaintenanceType=x.MaintenanceType,PlannedDate=x.PlannedDate.Date.AddDays(x.IntervalDays),IntervalDays=x.IntervalDays,AssignedTo=x.AssignedTo,Description=x.Description};_db.EquipmentMaintenances.Add(next);await _db.SaveChangesAsync();}
        return Ok(new{maintenance=ToDto(x),message=x.IntervalDays>0?"保養完成，設備已恢復閒置，並已建立下一次保養排程。":"保養完成，設備已恢復閒置。"});
    }
    [Authorize(Policy = "Equipment.Maintenance.Manage")]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var x=await _db.EquipmentMaintenances.FirstOrDefaultAsync(a=>a.Id==id); if(x==null)return NotFound(new{message="找不到保養紀錄。"}); if(x.Status!="待保養")return Conflict(new{message="只有待保養紀錄可以取消。"}); x.Status="已取消"; await _db.SaveChangesAsync(); return Ok(new{message="保養排程已取消。"});
    }
    private static EquipmentMaintenanceDto ToDto(EquipmentMaintenance x)=>new(){Id=x.Id,EquipmentCode=x.EquipmentCode,EquipmentName=x.Equipment?.EquipmentName,MaintenanceName=x.MaintenanceName,MaintenanceType=x.MaintenanceType,PlannedDate=x.PlannedDate,IntervalDays=x.IntervalDays,AssignedTo=x.AssignedTo,Status=x.Status,Description=x.Description,StartedAt=x.StartedAt,CompletedAt=x.CompletedAt,CompletedBy=x.CompletedBy,ResultRemark=x.ResultRemark,Cost=x.Cost};
}
