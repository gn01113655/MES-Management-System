using Microsoft.AspNetCore.Authorization;
using MES.API.Data;
using MES.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Controllers;

/// <summary>不良原因主檔查詢與維護。</summary>
[ApiController]
[Route("api/[controller]")]
public class DefectReasonController : ControllerBase
{
    private readonly MESDbContext _db;
    public DefectReasonController(MESDbContext db) => _db = db;

    [Authorize(Policy = "Quality.Abnormality.View")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true)
    {
        var query = _db.DefectReasons.AsNoTracking();
        if (activeOnly) query = query.Where(x => x.IsActive);
        return Ok(await query.OrderBy(x => x.DefectCode)
            .Select(x => new { x.Id, x.DefectCode, x.DefectName, x.Category, x.IsActive })
            .ToListAsync());
    }

    [Authorize(Policy = "Quality.Abnormality.Manage")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DefectReason input)
    {
        input.DefectCode = input.DefectCode.Trim();
        input.DefectName = input.DefectName.Trim();
        input.Category = string.IsNullOrWhiteSpace(input.Category) ? null : input.Category.Trim();
        if (string.IsNullOrWhiteSpace(input.DefectCode) || string.IsNullOrWhiteSpace(input.DefectName))
            return BadRequest(new { message = "不良代碼與不良原因不可空白。" });
        if (await _db.DefectReasons.AnyAsync(x => x.DefectCode == input.DefectCode))
            return Conflict(new { message = "不良代碼已存在。" });
        input.Id = 0;
        input.CreatedAt = DateTime.Now;
        input.UpdatedAt = null;
        _db.DefectReasons.Add(input);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { activeOnly = false },
            new { input.Id, input.DefectCode, input.DefectName, input.Category, input.IsActive });
    }

    [Authorize(Policy = "Quality.Abnormality.Manage")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] DefectReason input)
    {
        var row = await _db.DefectReasons.FindAsync(id);
        if (row == null) return NotFound(new { message = "找不到不良原因。" });
        var code = input.DefectCode.Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(input.DefectName))
            return BadRequest(new { message = "不良代碼與不良原因不可空白。" });
        if (await _db.DefectReasons.AnyAsync(x => x.Id != id && x.DefectCode == code))
            return Conflict(new { message = "不良代碼已存在。" });
        row.DefectCode = code;
        row.DefectName = input.DefectName.Trim();
        row.Category = string.IsNullOrWhiteSpace(input.Category) ? null : input.Category.Trim();
        row.IsActive = input.IsActive;
        row.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return Ok(new { row.Id, row.DefectCode, row.DefectName, row.Category, row.IsActive });
    }

    [Authorize(Policy = "Quality.Abnormality.Manage")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var row = await _db.DefectReasons.FindAsync(id);
        if (row == null) return NotFound(new { message = "找不到不良原因。" });
        row.IsActive = false;
        row.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return Ok(new { row.Id, row.DefectCode, row.DefectName, row.IsActive });
    }
}
