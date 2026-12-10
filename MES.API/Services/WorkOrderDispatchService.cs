using System.Data;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Exceptions;
using MES.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

/// <summary>工單派工、開工、完成與取消管理。</summary>
public class WorkOrderDispatchService
{
    private const string Assigned = "已派工";
    private const string InProgress = "執行中";
    private const string Completed = "已完成";
    private const string Cancelled = "已取消";
    private readonly MESDbContext _db;
    public WorkOrderDispatchService(MESDbContext db) => _db = db;

    public async Task<List<WorkOrderDispatchResponseDto>> GetAllAsync(int? workOrderId = null)
    {
        var q = Query();
        if (workOrderId.HasValue) q = q.Where(x => x.WorkOrderId == workOrderId.Value);
        return (await q.OrderByDescending(x => x.DispatchedAt).ToListAsync()).Select(Map).ToList();
    }

    public async Task<WorkOrderDispatchResponseDto?> GetByIdAsync(int id)
    {
        var x = await Query().FirstOrDefaultAsync(x => x.Id == id);
        return x == null ? null : Map(x);
    }

    public async Task<WorkOrderDispatchResponseDto> CreateAsync(WorkOrderDispatchCreateDto dto)
    {
        var operatorName = dto.Operator.Trim();
        if (operatorName.Length == 0) throw new BusinessException("作業人員不可空白。", 400);
        if (dto.PlannedEndTime <= dto.PlannedStartTime) throw new BusinessException("預計結束時間必須晚於預計開始時間。", 400);

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var step = await _db.WorkOrderRoutingSteps.Include(x => x.WorkOrder)
                .FirstOrDefaultAsync(x => x.Id == dto.WorkOrderRoutingStepId && x.WorkOrderId == dto.WorkOrderId);
            if (step == null) throw new BusinessException("找不到指定工單的製程站點。", 404);
            if (step.WorkOrder.Status is "Completed" or "Cancelled") throw new BusinessException("已完工或已取消的工單不可派工。", 409);
            if (step.Status != "Pending") throw new BusinessException("只有待加工的製程站點可以派工。", 409);
            if (!string.Equals(step.WorkstationCode, dto.WorkstationCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("派工工作站必須與工單製程途程指定的工作站一致。", 409);
            var workstation = await _db.Workstations.FirstOrDefaultAsync(x => x.WorkstationCode == step.WorkstationCode);
            if (workstation == null || workstation.Status != "Active") throw new BusinessException("指定工作站不存在或已停用。", 409);
            var equipment = await _db.Equipments.FirstOrDefaultAsync(x => x.EquipmentCode == dto.EquipmentCode && x.WorkstationCode == step.WorkstationCode);
            if (equipment == null || equipment.Status != "Idle") throw new BusinessException("指定設備不存在、未隸屬此工作站或目前不可派工。", 409);
            if (await _db.WorkOrderDispatches.AnyAsync(x => x.EquipmentCode == equipment.EquipmentCode && (x.Status == Assigned || x.Status == InProgress))) throw new BusinessException("此設備已有尚未完成的派工，不可重複派工。", 409);
            var active = await _db.WorkOrderDispatches.AnyAsync(x => x.WorkOrderRoutingStepId == step.Id && (x.Status == Assigned || x.Status == InProgress));
            if (active) throw new BusinessException("此製程站點已有尚未完成的派工紀錄。", 409);

            var prefix = $"派工{DateTime.Now:yyyyMMdd}-";
            var latest = await _db.WorkOrderDispatches.Where(x => x.DispatchNo.StartsWith(prefix))
                .OrderByDescending(x => x.DispatchNo).Select(x => x.DispatchNo).FirstOrDefaultAsync();
            var next = 1;
            if (!string.IsNullOrEmpty(latest) && int.TryParse(latest.Substring(prefix.Length), out var n)) next = n + 1;
            var entity = new WorkOrderDispatch
            {
                DispatchNo = prefix + next.ToString("D4"), WorkOrderId = step.WorkOrderId,
                WorkOrderRoutingStepId = step.Id, WorkstationCode = step.WorkstationCode, EquipmentCode = equipment.EquipmentCode,
                Operator = operatorName, PlannedStartTime = dto.PlannedStartTime,
                PlannedEndTime = dto.PlannedEndTime, Status = Assigned,
                DispatchedAt = DateTime.Now, Remark = dto.Remark?.Trim()
            };
            _db.WorkOrderDispatches.Add(entity);
            step.WorkOrder.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == entity.Id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderDispatchResponseDto> StartAsync(int id)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var dispatch = await _db.WorkOrderDispatches.Include(x => x.WorkOrder)
                .Include(x => x.WorkOrderRoutingStep)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (dispatch == null) throw new BusinessException("找不到派工紀錄。", 404);
            if (dispatch.Status != Assigned) throw new BusinessException("只有已派工的紀錄可以開始作業。", 409);
            if (dispatch.WorkOrder.Status is "Completed" or "Cancelled") throw new BusinessException("已完工或已取消的工單不可開工。", 409);
            var step = dispatch.WorkOrderRoutingStep;
            if (step.Status != "Pending") throw new BusinessException("此製程站點不是待加工狀態。", 409);
            var previousIncomplete = await _db.WorkOrderRoutingSteps.AnyAsync(x => x.WorkOrderId == dispatch.WorkOrderId && x.Sequence < step.Sequence && x.Status != "Completed");
            if (previousIncomplete) throw new BusinessException("前一製程站點尚未完成，不可開工。", 409);
            var anotherRunning = await _db.WorkOrderRoutingSteps.AnyAsync(x => x.WorkOrderId == dispatch.WorkOrderId && x.Status == "InProgress");
            if (anotherRunning) throw new BusinessException("此工單已有其他製程站點正在作業。", 409);
            if (!string.IsNullOrWhiteSpace(dispatch.EquipmentCode))
            {
                var equipment = await _db.Equipments.FirstOrDefaultAsync(x => x.EquipmentCode == dispatch.EquipmentCode);
                if (equipment == null || equipment.Status != "Idle") throw new BusinessException("派工設備不存在或目前不可使用。", 409);
                equipment.Status = "Running"; equipment.UpdatedAt = DateTime.Now;
            }
            step.Status = "InProgress";
            step.ActualStartDate = DateTime.Now;
            dispatch.Status = InProgress;
            dispatch.StartedAt = DateTime.Now;
            dispatch.WorkOrder.Status = "InProgress";
            dispatch.WorkOrder.ActualStartDate ??= DateTime.Now;
            dispatch.WorkOrder.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderDispatchResponseDto> CompleteAsync(int id)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var dispatch = await _db.WorkOrderDispatches.Include(x => x.WorkOrder)
                .Include(x => x.WorkOrderRoutingStep).FirstOrDefaultAsync(x => x.Id == id);
            if (dispatch == null) throw new BusinessException("找不到派工紀錄。", 404);
            if (dispatch.Status != InProgress) throw new BusinessException("只有執行中的派工可以完成。", 409);
            if (dispatch.WorkOrderRoutingStep.Status != "InProgress") throw new BusinessException("工單製程站點狀態不一致，無法完成派工。", 409);
            var hasCompletedReport = await _db.ProductionWorkReports.AnyAsync(x => x.WorkOrderRoutingStepId == dispatch.WorkOrderRoutingStepId && x.Status == "已完成");
            if (!hasCompletedReport) throw new BusinessException("請先完成此製程站點的生產報工，再完成派工。", 409);
            dispatch.Status = Completed;
            if (!string.IsNullOrWhiteSpace(dispatch.EquipmentCode))
            {
                var equipment = await _db.Equipments.FirstOrDefaultAsync(x => x.EquipmentCode == dispatch.EquipmentCode);
                if (equipment != null && equipment.Status == "Running") { equipment.Status = "Idle"; equipment.UpdatedAt = DateTime.Now; }
            }
            dispatch.CompletedAt = DateTime.Now;
            dispatch.WorkOrderRoutingStep.Status = "Completed";
            dispatch.WorkOrderRoutingStep.ActualEndDate = DateTime.Now;
            dispatch.WorkOrder.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderDispatchResponseDto> CancelAsync(int id, WorkOrderDispatchCancelDto dto)
    {
        var reason = dto.Reason.Trim();
        if (reason.Length == 0) throw new BusinessException("取消原因不可空白。", 400);
        var dispatch = await _db.WorkOrderDispatches.Include(x => x.WorkOrder).FirstOrDefaultAsync(x => x.Id == id);
        if (dispatch == null) throw new BusinessException("找不到派工紀錄。", 404);
        if (dispatch.Status != Assigned) throw new BusinessException("只有尚未開工的派工可以取消。", 409);
        dispatch.Status = Cancelled;
        dispatch.CancelledAt = DateTime.Now;
        dispatch.Remark = string.IsNullOrWhiteSpace(dispatch.Remark) ? $"取消原因：{reason}" : dispatch.Remark + $"\n取消原因：{reason}";
        dispatch.WorkOrder.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == id));
    }

    private IQueryable<WorkOrderDispatch> Query() => _db.WorkOrderDispatches.AsNoTracking()
        .Include(x => x.WorkOrder).Include(x => x.WorkOrderRoutingStep).Include(x => x.Workstation).Include(x => x.Equipment);

    private static WorkOrderDispatchResponseDto Map(WorkOrderDispatch x) => new()
    {
        Id = x.Id, DispatchNo = x.DispatchNo, WorkOrderId = x.WorkOrderId,
        WorkOrderNo = x.WorkOrder.WorkOrderNo, WorkOrderRoutingStepId = x.WorkOrderRoutingStepId,
        WorkstationCode = x.WorkstationCode, EquipmentCode = x.EquipmentCode, EquipmentName = x.Equipment?.EquipmentName, Sequence = x.WorkOrderRoutingStep.Sequence,
        ProcessName = x.WorkOrderRoutingStep.ProcessName, WorkstationName = x.Workstation.WorkstationName, Operator = x.Operator,
        PlannedStartTime = x.PlannedStartTime, PlannedEndTime = x.PlannedEndTime,
        Status = x.Status, DispatchedAt = x.DispatchedAt, StartedAt = x.StartedAt,
        CompletedAt = x.CompletedAt, CancelledAt = x.CancelledAt, Remark = x.Remark
    };
}

