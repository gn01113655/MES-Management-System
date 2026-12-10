using System.Data;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Exceptions;
using MES.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

/// <summary>現場生產報工業務規則。此服務不更新工單累計完工數量，避免與工單完工功能重複計算。</summary>
public class ProductionReportingService
{
    private const string InProgress = "作業中";
    private const string Completed = "已完成";
    private const string Cancelled = "已取消";
    private readonly MESDbContext _db;
    public ProductionReportingService(MESDbContext db) => _db = db;

    public async Task<List<ProductionWorkReportResponseDto>> GetAllAsync(int? workOrderId)
    {
        var query = Query();
        if (workOrderId.HasValue) query = query.Where(x => x.WorkOrderId == workOrderId.Value);
        var rows = await query.OrderByDescending(x => x.StartTime).ToListAsync();
        return rows.Select(Map).ToList();
    }

    public async Task<ProductionWorkReportResponseDto?> GetByIdAsync(int id)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.Id == id);
        return row == null ? null : Map(row);
    }

    public async Task<ProductionWorkReportResponseDto> StartAsync(ProductionWorkReportStartDto dto)
    {
        var operatorName = dto.Operator.Trim();
        if (operatorName.Length == 0) throw new BusinessException("作業人員不可空白。", 400);
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var step = await _db.WorkOrderRoutingSteps
                .Include(x => x.WorkOrder)
                .FirstOrDefaultAsync(x => x.Id == dto.WorkOrderRoutingStepId && x.WorkOrderId == dto.WorkOrderId);
            if (step == null) throw new BusinessException("找不到指定工單的製程站點。", 404);
            if (step.WorkOrder.Status is "Completed" or "Cancelled")
                throw new BusinessException("已完工或已取消的工單不可報工。", 409);
            if (step.Status != "InProgress")
                throw new BusinessException("請先至製程管理啟動此製程站點，再開始生產報工。", 409);

            var hasOpenReport = await _db.ProductionWorkReports
                .AnyAsync(x => x.WorkOrderRoutingStepId == step.Id && x.Status == InProgress);
            if (hasOpenReport) throw new BusinessException("此製程站點已有尚未完成的報工，請先完成或取消該筆報工。", 409);

            var today = DateTime.Today;
            var prefix = $"PR{today:yyyyMMdd}-";
            var numbers = await _db.ProductionWorkReports
                .Where(x => x.ReportNo.StartsWith(prefix))
                .Select(x => x.ReportNo.Substring(prefix.Length))
                .ToListAsync();
            var next = numbers.Select(x => int.TryParse(x, out var n) ? n : 0).DefaultIfEmpty(0).Max() + 1;
            var activeDispatch = await _db.WorkOrderDispatches.FirstOrDefaultAsync(x => x.WorkOrderRoutingStepId == step.Id && x.Status == "執行中");
            if (activeDispatch == null) throw new BusinessException("請先透過有效派工開工，再進行設備報工。", 409);
            if (!string.IsNullOrWhiteSpace(dto.EquipmentCode) && dto.EquipmentCode != activeDispatch.EquipmentCode) throw new BusinessException("報工設備必須與目前執行中的派工設備一致。", 409);
            var report = new ProductionWorkReport
            {
                ReportNo = prefix + next.ToString("D4"),
                WorkOrderId = step.WorkOrderId,
                WorkOrderRoutingStepId = step.Id,
                WorkstationCode = step.WorkstationCode,
                EquipmentCode = activeDispatch.EquipmentCode,
                Operator = operatorName,
                StartTime = DateTime.Now,
                Status = InProgress,
                Remark = dto.Remark?.Trim(),
                CreatedAt = DateTime.Now
            };
            _db.ProductionWorkReports.Add(report);
            step.WorkOrder.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == report.Id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<ProductionWorkReportResponseDto> CompleteAsync(int id, ProductionWorkReportCompleteDto dto)
    {
        if (dto.GoodQuantity < 0 || dto.DefectQuantity < 0)
            throw new BusinessException("良品數量及不良品數量不可小於 0。", 400);
        if (dto.GoodQuantity + dto.DefectQuantity <= 0)
            throw new BusinessException("良品數量與不良品數量至少須有一項大於 0。", 400);
        if (dto.Defects.Any(x => x.DefectQuantity <= 0 || string.IsNullOrWhiteSpace(x.DefectCode) || string.IsNullOrWhiteSpace(x.DefectName)))
            throw new BusinessException("不良原因明細必須填寫代碼、原因，且數量須大於 0。", 400);
        if (dto.Defects.Sum(x => x.DefectQuantity) != dto.DefectQuantity)
            throw new BusinessException("不良原因明細數量合計必須等於不良品數量。", 400);
        if (dto.DefectQuantity > 0 && dto.Defects.Count == 0)
            throw new BusinessException("有不良品數量時，必須至少新增一筆不良原因明細。", 400);

        // 不良代碼必須來自啟用中的不良原因主檔，避免手動輸入不存在或已停用的代碼。
        foreach (var defect in dto.Defects)
        {
            var master = await _db.DefectReasons.AsNoTracking()
                .FirstOrDefaultAsync(x => x.DefectCode == defect.DefectCode.Trim() && x.IsActive);
            if (master == null)
                throw new BusinessException($"不良代碼 {defect.DefectCode} 不存在或已停用，請重新選擇。", 400);
            if (!string.Equals(master.DefectName, defect.DefectName.Trim(), StringComparison.Ordinal))
                throw new BusinessException($"不良代碼 {defect.DefectCode} 與不良原因不一致，請重新選擇。", 400);
        }

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var report = await _db.ProductionWorkReports
                .Include(x => x.WorkOrder)
                .Include(x => x.WorkOrderRoutingStep)
                .Include(x => x.Defects)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (report == null) throw new BusinessException("找不到報工紀錄。", 404);
            if (report.Status != InProgress) throw new BusinessException("只有作業中的報工可以登錄完工。", 409);
            if (report.WorkOrder.Status is "Completed" or "Cancelled") throw new BusinessException("已完工或已取消的工單不可繼續報工。", 409);

            var alreadyReported = await _db.ProductionWorkReports
                .Where(x => x.WorkOrderRoutingStepId == report.WorkOrderRoutingStepId && x.Status == Completed)
                .SumAsync(x => (int?)(x.GoodQuantity + x.DefectQuantity)) ?? 0;
            var stepCapacity = report.WorkOrder.PlannedQuantity;
            if (alreadyReported + dto.GoodQuantity + dto.DefectQuantity > stepCapacity)
                throw new BusinessException($"此製程累計報工數量不可超過工單預計數量 {stepCapacity}。", 409);

            report.GoodQuantity = dto.GoodQuantity;
            report.DefectQuantity = dto.DefectQuantity;
            report.EndTime = DateTime.Now;
            report.Status = Completed;
            if (!string.IsNullOrWhiteSpace(dto.Remark)) report.Remark = string.IsNullOrWhiteSpace(report.Remark) ? dto.Remark.Trim() : report.Remark + "\n" + dto.Remark.Trim();
            foreach (var defect in dto.Defects)
                report.Defects.Add(new ProductionReportDefect
                {
                    DefectCode = defect.DefectCode.Trim(), DefectName = defect.DefectName.Trim(),
                    DefectQuantity = defect.DefectQuantity, Remark = defect.Remark?.Trim()
                });
            report.WorkOrder.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<ProductionWorkReportResponseDto> CancelAsync(int id, ProductionWorkReportCancelDto dto)
    {
        var reason = dto.Reason.Trim();
        if (reason.Length == 0) throw new BusinessException("取消原因不可空白。", 400);
        var report = await _db.ProductionWorkReports.Include(x => x.WorkOrder).FirstOrDefaultAsync(x => x.Id == id);
        if (report == null) throw new BusinessException("找不到報工紀錄。", 404);
        if (report.Status != InProgress) throw new BusinessException("只有作業中的報工可以取消。", 409);
        report.Status = Cancelled;
        report.EndTime = DateTime.Now;
        report.Remark = string.IsNullOrWhiteSpace(report.Remark) ? $"取消原因：{reason}" : report.Remark + $"\n取消原因：{reason}";
        report.UpdatedAt = DateTime.Now;
        report.WorkOrder.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == id));
    }

    private IQueryable<ProductionWorkReport> Query() => _db.ProductionWorkReports
        .AsNoTracking().Include(x => x.WorkOrder).Include(x => x.WorkOrderRoutingStep)
        .Include(x => x.Workstation).Include(x => x.Equipment).Include(x => x.Defects);

    private static ProductionWorkReportResponseDto Map(ProductionWorkReport x) => new()
    {
        Id = x.Id, ReportNo = x.ReportNo, WorkOrderId = x.WorkOrderId,
        WorkOrderNo = x.WorkOrder.WorkOrderNo, WorkOrderRoutingStepId = x.WorkOrderRoutingStepId,
        Sequence = x.WorkOrderRoutingStep.Sequence, ProcessCode = x.WorkOrderRoutingStep.ProcessCode,
        WorkstationCode = x.WorkstationCode, WorkstationName = x.Workstation.WorkstationName, EquipmentCode = x.EquipmentCode, EquipmentName = x.Equipment?.EquipmentName,
        Operator = x.Operator,
        StartTime = x.StartTime, EndTime = x.EndTime, GoodQuantity = x.GoodQuantity,
        DefectQuantity = x.DefectQuantity, Status = x.Status, Remark = x.Remark,
        Defects = x.Defects.OrderBy(d => d.Id).Select(d => new ProductionReportDefectResponseDto
        { Id = d.Id, DefectCode = d.DefectCode, DefectName = d.DefectName, DefectQuantity = d.DefectQuantity, Remark = d.Remark }).ToList()
    };
}
