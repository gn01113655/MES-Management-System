using Microsoft.AspNetCore.Authorization;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Controllers;

[ApiController]
[Route("api/equipments")]
[Produces("application/json")]
public class EquipmentController : ControllerBase
{
    private static readonly string[] AllowedStatuses = ["Idle", "Running", "Maintenance", "Disabled"];
    private readonly MESDbContext _db;
    public EquipmentController(MESDbContext db) => _db = db;

    [Authorize(Policy = "Equipment.View")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? workstationCode, [FromQuery] bool activeOnly = false)
    {
        var q = _db.Equipments.AsNoTracking().Include(x => x.Workstation).AsQueryable();
        if (!string.IsNullOrWhiteSpace(workstationCode)) q = q.Where(x => x.WorkstationCode == workstationCode);
        if (activeOnly) q = q.Where(x => x.Status != "Disabled");
        return Ok(await q.OrderBy(x => x.WorkstationCode).ThenBy(x => x.EquipmentCode).Select(x => new EquipmentDto {
            EquipmentCode=x.EquipmentCode, EquipmentName=x.EquipmentName, EquipmentType=x.EquipmentType, Model=x.Model, Manufacturer=x.Manufacturer, SerialNumber=x.SerialNumber, WorkstationCode=x.WorkstationCode, WorkstationName=x.Workstation.WorkstationName, Status=x.Status, PurchaseDate=x.PurchaseDate, Remark=x.Remark, CreatedAt=x.CreatedAt, UpdatedAt=x.UpdatedAt
        }).ToListAsync());
    }

    [Authorize(Policy = "Equipment.View")]
    [HttpGet("{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var x = await _db.Equipments.AsNoTracking().Include(x => x.Workstation).FirstOrDefaultAsync(x => x.EquipmentCode == code);
        return x == null ? NotFound(new { message="找不到設備資料。" }) : Ok(ToDto(x));
    }

    [Authorize(Policy = "Equipment.Manage")]
    [HttpPost]
    public async Task<IActionResult> Create(EquipmentSaveDto dto)
    {
        var code=dto.EquipmentCode.Trim();
        if (await _db.Equipments.AnyAsync(x => x.EquipmentCode == code)) return Conflict(new { message="設備編號已存在。" });
        if (!await _db.Workstations.AnyAsync(x => x.WorkstationCode == dto.WorkstationCode && x.Status == "Active")) return BadRequest(new { message="工作站不存在或未啟用。" });
        if (!AllowedStatuses.Contains(dto.Status) || dto.Status == "Running")
            return BadRequest(new { message = "設備狀態僅可設定為 Idle、Maintenance 或 Disabled；Running 由派工流程控制。" });
        var x = new Equipment { EquipmentCode=code, EquipmentName=dto.EquipmentName.Trim(), EquipmentType=dto.EquipmentType.Trim(), Model=dto.Model?.Trim(), Manufacturer=dto.Manufacturer?.Trim(), SerialNumber=dto.SerialNumber?.Trim(), WorkstationCode=dto.WorkstationCode, Status=dto.Status, PurchaseDate=dto.PurchaseDate, Remark=dto.Remark?.Trim() };
        _db.Equipments.Add(x); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetByCode), new { code=x.EquipmentCode }, ToDto(await _db.Equipments.Include(e=>e.Workstation).FirstAsync(e=>e.EquipmentCode==x.EquipmentCode)));
    }

    [Authorize(Policy = "Equipment.Manage")]
    [HttpPut("{code}")]
    public async Task<IActionResult> Update(string code, EquipmentSaveDto dto)
    {
        var x=await _db.Equipments.FirstOrDefaultAsync(e=>e.EquipmentCode==code);
        if(x==null) return NotFound(new { message="找不到設備資料。" });
        if(x.Status=="Running" || await _db.WorkOrderDispatches.AnyAsync(d=>d.EquipmentCode==code && (d.Status=="已派工" || d.Status=="執行中"))) return Conflict(new { message="設備已有有效派工或正在運轉，不可修改基本資料。" });
        if(!await _db.Workstations.AnyAsync(w=>w.WorkstationCode==dto.WorkstationCode && w.Status=="Active")) return BadRequest(new { message="工作站不存在或未啟用。" });
        if(!AllowedStatuses.Contains(dto.Status)) return BadRequest(new { message="設備狀態不合法。" });
        if(dto.Status=="Running") return BadRequest(new { message="設備運轉狀態只能由派工開工流程控制。" });
        x.EquipmentName=dto.EquipmentName.Trim(); x.EquipmentType=dto.EquipmentType.Trim(); x.Model=dto.Model?.Trim(); x.Manufacturer=dto.Manufacturer?.Trim(); x.SerialNumber=dto.SerialNumber?.Trim(); x.WorkstationCode=dto.WorkstationCode; x.Status=dto.Status; x.PurchaseDate=dto.PurchaseDate; x.Remark=dto.Remark?.Trim(); x.UpdatedAt=DateTime.Now;
        await _db.SaveChangesAsync(); return Ok(ToDto(await _db.Equipments.Include(e=>e.Workstation).FirstAsync(e=>e.EquipmentCode==code)));
    }

    [Authorize(Policy = "Equipment.Manage")]
    [HttpPatch("{code}/status")]
    public async Task<IActionResult> ChangeStatus(string code, EquipmentStatusDto dto)
    {
        var x=await _db.Equipments.FirstOrDefaultAsync(e=>e.EquipmentCode==code);
        if(x==null) return NotFound(new { message="找不到設備資料。" });
        if(!AllowedStatuses.Contains(dto.Status) || dto.Status=="Running") return BadRequest(new { message="狀態僅可設定為 Idle、Maintenance 或 Disabled；Running 由派工流程控制。" });
        if(x.Status=="Running" || await _db.WorkOrderDispatches.AnyAsync(d=>d.EquipmentCode==code && (d.Status=="已派工" || d.Status=="執行中"))) return Conflict(new { message="設備有有效派工，不可變更狀態。" });
        x.Status=dto.Status; x.UpdatedAt=DateTime.Now; await _db.SaveChangesAsync(); return Ok(new { message="設備狀態已更新。", status=x.Status });
    }

    private static EquipmentDto ToDto(Equipment x) => new() { EquipmentCode=x.EquipmentCode, EquipmentName=x.EquipmentName, EquipmentType=x.EquipmentType, Model=x.Model, Manufacturer=x.Manufacturer, SerialNumber=x.SerialNumber, WorkstationCode=x.WorkstationCode, WorkstationName=x.Workstation?.WorkstationName ?? "", Status=x.Status, PurchaseDate=x.PurchaseDate, Remark=x.Remark, CreatedAt=x.CreatedAt, UpdatedAt=x.UpdatedAt };
}
