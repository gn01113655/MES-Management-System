using MES.API.Data;
using MES.API.DTOs;
using MES.API.Exceptions;
using MES.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

public class ProcessManagementService
{
    private readonly MESDbContext _db;
    public ProcessManagementService(MESDbContext db) => _db = db;

    public async Task<List<WorkstationDto>> GetWorkstationsAsync() =>
        await _db.Workstations.AsNoTracking().OrderBy(x => x.WorkstationCode)
            .Select(x => new WorkstationDto { WorkstationCode=x.WorkstationCode, WorkstationName=x.WorkstationName, Location=x.Location, Status=x.Status }).ToListAsync();

    public async Task<WorkstationDto> SaveWorkstationAsync(WorkstationDto dto, bool isNew)
    {
        if (isNew)
        {
            if (await _db.Workstations.AnyAsync(x => x.WorkstationCode == dto.WorkstationCode)) throw new BusinessException("工作站編號已存在。", 409);
            _db.Workstations.Add(new Workstation { WorkstationCode=dto.WorkstationCode.Trim(), WorkstationName=dto.WorkstationName.Trim(), Location=dto.Location?.Trim(), Status=dto.Status });
        }
        else
        {
            var row = await _db.Workstations.FindAsync(dto.WorkstationCode);
            if (row == null) throw new BusinessException("找不到工作站。", 404);
            row.WorkstationName=dto.WorkstationName.Trim(); row.Location=dto.Location?.Trim(); row.Status=dto.Status;
        }
        await _db.SaveChangesAsync();
        return (await GetWorkstationsAsync()).First(x => x.WorkstationCode == dto.WorkstationCode);
    }

    public async Task<List<ProcessDto>> GetProcessesAsync() =>
        await _db.Processes.AsNoTracking().OrderBy(x => x.ProcessCode)
            .Select(x => new ProcessDto { ProcessCode=x.ProcessCode, ProcessName=x.ProcessName, Description=x.Description, StandardTimeMinutes=x.StandardTimeMinutes, Status=x.Status }).ToListAsync();

    public async Task<ProcessDto> SaveProcessAsync(ProcessDto dto, bool isNew)
    {
        if (dto.StandardTimeMinutes < 0) throw new BusinessException("標準工時不可小於 0。", 400);
        if (isNew)
        {
            if (await _db.Processes.AnyAsync(x => x.ProcessCode == dto.ProcessCode)) throw new BusinessException("製程編號已存在。", 409);
            _db.Processes.Add(new Process { ProcessCode=dto.ProcessCode.Trim(), ProcessName=dto.ProcessName.Trim(), Description=dto.Description?.Trim(), StandardTimeMinutes=dto.StandardTimeMinutes, Status=dto.Status });
        }
        else
        {
            var row = await _db.Processes.FindAsync(dto.ProcessCode);
            if (row == null) throw new BusinessException("找不到製程。", 404);
            row.ProcessName=dto.ProcessName.Trim(); row.Description=dto.Description?.Trim(); row.StandardTimeMinutes=dto.StandardTimeMinutes; row.Status=dto.Status;
        }
        await _db.SaveChangesAsync();
        return (await GetProcessesAsync()).First(x => x.ProcessCode == dto.ProcessCode);
    }

    public async Task<List<ProductRoutingDto>> GetRoutingsAsync(string? productCode = null)
    {
        var q = _db.ProductRoutings.AsNoTracking().Include(x => x.Product)
            .Include(x => x.Steps).ThenInclude(x => x.Process)
            .Include(x => x.Steps).ThenInclude(x => x.Workstation).AsQueryable();
        if (!string.IsNullOrWhiteSpace(productCode)) q = q.Where(x => x.ProductCode == productCode);
        var rows = await q.OrderBy(x => x.ProductCode).ThenByDescending(x => x.Version).ToListAsync();
        return rows.Select(x => new ProductRoutingDto {
            Id=x.Id, ProductCode=x.ProductCode, ProductName=x.Product.ProductName,
            RoutingName=x.RoutingName, Version=x.Version, IsActive=x.IsActive,
            Steps=x.Steps.OrderBy(s=>s.Sequence).Select(s=>new ProductRoutingStepDto {
                Id=s.Id, Sequence=s.Sequence, ProcessCode=s.ProcessCode, ProcessName=s.Process.ProcessName,
                WorkstationCode=s.WorkstationCode, WorkstationName=s.Workstation.WorkstationName,
                StandardTimeMinutes=s.StandardTimeMinutes
            }).ToList()
        }).ToList();
    }

    public async Task<ProductRoutingDto> CreateRoutingVersionAsync(ProductRoutingSaveDto dto)
    {
        if (dto.Steps == null || dto.Steps.Count == 0) throw new BusinessException("製程途程至少需要一個站點。", 400);
        if (dto.Steps.Select(x=>x.Sequence).Distinct().Count() != dto.Steps.Count) throw new BusinessException("製程序號不可重複。", 400);
        if (dto.Steps.Select(x=>x.ProcessCode).Distinct().Count() != dto.Steps.Count) throw new BusinessException("同一途程不可重複加入相同製程。", 400);
        var product = await _db.Products.FirstOrDefaultAsync(x=>x.ProductCode==dto.ProductCode);
        if (product == null) throw new BusinessException("產品不存在。", 404);
        foreach (var s in dto.Steps)
        {
            var process = await _db.Processes.FirstOrDefaultAsync(x=>x.ProcessCode==s.ProcessCode && x.Status=="Active");
            if (process == null) throw new BusinessException($"製程 {s.ProcessCode} 不存在或已停用。", 400);
            var station = await _db.Workstations.FirstOrDefaultAsync(x=>x.WorkstationCode==s.WorkstationCode && x.Status=="Active");
            if (station == null) throw new BusinessException($"工作站 {s.WorkstationCode} 不存在或已停用。", 400);
            if (s.StandardTimeMinutes.HasValue && s.StandardTimeMinutes.Value < 0) throw new BusinessException("標準工時不可小於 0。", 400);
        }
        await using var tx = await _db.Database.BeginTransactionAsync();
        var previous = await _db.ProductRoutings.Where(x=>x.ProductCode==dto.ProductCode).ToListAsync();
        var version = previous.Count == 0 ? 1 : previous.Max(x=>x.Version)+1;
        foreach (var old in previous) old.IsActive=false;
        var routing = new ProductRouting { ProductCode=dto.ProductCode, RoutingName=dto.RoutingName.Trim(), Version=version, IsActive=dto.IsActive, CreatedAt=DateTime.Now };
        foreach (var s in dto.Steps.OrderBy(x=>x.Sequence))
        {
            var process = await _db.Processes.FindAsync(s.ProcessCode);
            routing.Steps.Add(new ProductRoutingStep {
                Sequence=s.Sequence, ProcessCode=s.ProcessCode, WorkstationCode=s.WorkstationCode,
                StandardTimeMinutes=s.StandardTimeMinutes ?? process!.StandardTimeMinutes
            });
        }
        _db.ProductRoutings.Add(routing);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return (await GetRoutingsAsync(dto.ProductCode)).First(x=>x.Id==routing.Id);
    }

    public async Task DeactivateRoutingAsync(int id)
    {
        var row = await _db.ProductRoutings.FindAsync(id);
        if (row == null) throw new BusinessException("找不到產品製程途程。", 404);
        row.IsActive=false;
        await _db.SaveChangesAsync();
    }
}
