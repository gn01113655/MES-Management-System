using System.Data;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Exceptions;
using MES.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

public class WorkOrderService
{
    private readonly MESDbContext _db;
    public WorkOrderService(MESDbContext db) => _db = db;

    public async Task<List<WorkOrderResponseDto>> GetAllAsync()
    {
        var rows = await Query().OrderByDescending(x => x.CreatedAt).ToListAsync();
        return rows.Select(Map).ToList();
    }

    public async Task<WorkOrderResponseDto?> GetByIdAsync(int id)
    {
        var row = await Query().FirstOrDefaultAsync(x => x.Id == id);
        return row == null ? null : Map(row);
    }

    public async Task<WorkOrderResponseDto> CreateAsync(WorkOrderCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ProductCode))
            throw new BusinessException("產品編號不可空白。", 400);
        if (dto.PlannedQuantity <= 0)
            throw new BusinessException("預計生產數量必須大於 0。", 400);
        if (dto.PlannedEndDate < dto.PlannedStartDate)
            throw new BusinessException("預計結束日期不可早於開始日期。", 400);

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            // 工單編號由 API 後端產生：WO + yyyyMMdd + 當日四位流水號。
            // Serializable 交易搭配 WorkOrderNo 唯一索引，降低多人同時建立時的重號風險。
            var no = await GenerateWorkOrderNoAsync();
            var product = await _db.Products.FirstOrDefaultAsync(x => x.ProductCode == dto.ProductCode.Trim());
            if (product == null) throw new BusinessException("產品不存在。", 404);

            var bom = await _db.ProductMaterials
                .Include(x => x.Material)
                .Where(x => x.ProductCode == product.ProductCode)
                .ToListAsync();
            if (bom.Count == 0) throw new BusinessException("此產品尚未建立 BOM，無法建立工單。", 400);
            if (bom.Any(x => !x.Material.IsActive))
                throw new BusinessException("BOM 包含已停用物料，請先調整 BOM。", 400);

            var wo = new WorkOrder {
                WorkOrderNo = no, ProductCode = product.ProductCode,
                PlannedQuantity = dto.PlannedQuantity, Status = "Planned",
                PlannedStartDate = dto.PlannedStartDate, PlannedEndDate = dto.PlannedEndDate,
                Remark = dto.Remark?.Trim(), CreatedAt = DateTime.Now
            };
            foreach (var item in bom)
                wo.Materials.Add(new WorkOrderMaterial {
                    MaterialCode = item.MaterialCode,
                    RequiredQuantity = decimal.Round(item.RequiredQuantity * dto.PlannedQuantity, 3),
                    CreatedAt = DateTime.Now
                });
            // 若產品已有啟用中的製程途程，建立工單時複製快照；未設定途程時仍允許建立工單。
            var activeRouting = await _db.ProductRoutings
                .Include(x => x.Steps).ThenInclude(x => x.Process)
                .Include(x => x.Steps).ThenInclude(x => x.Workstation)
                .Where(x => x.ProductCode == product.ProductCode && x.IsActive)
                .OrderByDescending(x => x.Version)
                .FirstOrDefaultAsync();
            if (activeRouting != null)
            {
                foreach (var step in activeRouting.Steps.OrderBy(x => x.Sequence))
                {
                    if (step.Process.Status != "Active" || step.Workstation.Status != "Active")
                        throw new BusinessException($"製程 {step.ProcessCode} 或工作站 {step.WorkstationCode} 已停用，無法建立工單。", 409);
                    wo.RoutingSteps.Add(new WorkOrderRoutingStep
                    {
                        Sequence = step.Sequence,
                        ProcessCode = step.ProcessCode,
                        ProcessName = step.Process.ProcessName,
                        WorkstationCode = step.WorkstationCode,
                        WorkstationName = step.Workstation.WorkstationName,
                        StandardTimeMinutes = step.StandardTimeMinutes,
                        Status = "Pending"
                    });
                }
            }
            _db.WorkOrders.Add(wo);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == wo.Id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderResponseDto> UpdateAsync(int id, WorkOrderUpdateDto dto)
    {
        if (dto.PlannedQuantity <= 0) throw new BusinessException("預計生產數量必須大於 0。", 400);
        if (dto.PlannedEndDate < dto.PlannedStartDate) throw new BusinessException("預計完工日期不可早於預計開工日期。", 400);
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var wo = await _db.WorkOrders.Include(x => x.Materials).Include(x => x.RoutingSteps).FirstOrDefaultAsync(x => x.Id == id);
            if (wo == null) throw new BusinessException("找不到工單。", 404);
            if (wo.Status != "Planned" || wo.Materials.Any(x => x.IssuedQuantity > 0) || wo.RoutingSteps.Any(x => x.Status != "Pending"))
                throw new BusinessException("工單僅限尚未開工、未領料且製程尚未啟動時修改。", 409);
            var hasDispatch = await _db.WorkOrderDispatches.AnyAsync(x => x.WorkOrderId == id && x.Status != "已取消");
            if (hasDispatch) throw new BusinessException("工單已有派工紀錄，請先取消派工後再修改。", 409);

            // 依工單建立時的 BOM 快照比例調整需求量，不重新讀取目前 BOM，避免 BOM 更新影響既有工單。
            if (dto.PlannedQuantity != wo.PlannedQuantity)
            {
                foreach (var material in wo.Materials)
                {
                    var perUnit = material.RequiredQuantity / wo.PlannedQuantity;
                    material.RequiredQuantity = decimal.Round(perUnit * dto.PlannedQuantity, 3);
                    material.UpdatedAt = DateTime.Now;
                }
            }
            wo.PlannedQuantity = dto.PlannedQuantity;
            wo.PlannedStartDate = dto.PlannedStartDate;
            wo.PlannedEndDate = dto.PlannedEndDate;
            wo.Remark = dto.Remark?.Trim();
            wo.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderResponseDto> IssueAsync(int id, WorkOrderQuantityDto dto)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try {
            var wo = await _db.WorkOrders.Include(x => x.Materials).FirstOrDefaultAsync(x => x.Id == id);
            EnsureActive(wo);
            var line = wo!.Materials.FirstOrDefault(x => x.MaterialCode == dto.MaterialCode);
            if (line == null) throw new BusinessException("此物料不在工單 BOM 快照中。", 404);
            if (dto.Quantity <= 0) throw new BusinessException("領料數量必須大於 0。", 400);
            if (line.IssuedQuantity + dto.Quantity > line.RequiredQuantity)
                throw new BusinessException("領料數量超過工單需求量。", 409);

            var activeMaterial = await _db.Materials.AnyAsync(x => x.MaterialCode == line.MaterialCode && x.IsActive);
            if (!activeMaterial) throw new BusinessException("物料不存在或已停用，無法領料。", 409);
            var stock = await _db.MaterialStocks.FirstOrDefaultAsync(x => x.MaterialCode == line.MaterialCode);
            if (stock == null || stock.Quantity < dto.Quantity)
                throw new BusinessException("物料庫存不足。", 409);
            stock.Quantity -= dto.Quantity; stock.UpdatedAt = DateTime.Now;
            line.IssuedQuantity += dto.Quantity; line.UpdatedAt = DateTime.Now;
            wo.Status = "InProgress"; wo.ActualStartDate ??= DateTime.Now; wo.UpdatedAt = DateTime.Now;
            _db.MaterialTransactions.Add(new MaterialTransaction {
                MaterialCode = line.MaterialCode, TransactionType = "OUT",
                Quantity = dto.Quantity, TransactionDate = DateTime.Now,
                Remark = $"工單領料：{wo.WorkOrderNo}", WorkOrderNo = wo.WorkOrderNo
            });
            await _db.SaveChangesAsync(); await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        } catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderResponseDto> ConsumeAsync(int id, WorkOrderQuantityDto dto)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try {
            var wo = await _db.WorkOrders.Include(x => x.Materials).FirstOrDefaultAsync(x => x.Id == id);
            EnsureActive(wo);
            var line = wo!.Materials.FirstOrDefault(x => x.MaterialCode == dto.MaterialCode);
            if (line == null) throw new BusinessException("此物料不在工單 BOM 快照中。", 404);
            if (dto.Quantity <= 0) throw new BusinessException("耗用數量必須大於 0。", 400);
            if (line.ConsumedQuantity + line.ReturnedQuantity + dto.Quantity > line.IssuedQuantity)
                throw new BusinessException("耗用數量不可超過尚未退回的已領料數量。", 409);
            line.ConsumedQuantity += dto.Quantity; line.UpdatedAt = DateTime.Now;
            wo.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        } catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderResponseDto> CompleteAsync(int id, WorkOrderCompletionDto dto)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try {
            var wo = await _db.WorkOrders.Include(x => x.RoutingSteps).FirstOrDefaultAsync(x => x.Id == id);
            EnsureActive(wo);
            if (wo!.RoutingSteps.Any() && wo.RoutingSteps.Any(x => x.Status != "Completed"))
                throw new BusinessException("工單仍有未完成的製程站點，請先完成所有製程再登記工單完工。", 409);
            if (dto.CompletedQuantity <= 0) throw new BusinessException("完工數量必須大於 0。", 400);
            if (wo!.CompletedQuantity + dto.CompletedQuantity > wo.PlannedQuantity)
                throw new BusinessException("累計完工數量不可超過工單預計數量。", 409);
            // 呼叫工單完工 API 代表使用者確認結案。
            // 允許部分完工：累計完工數量可小於計畫數量，但不得超過計畫數量。
            var completedAt = DateTime.Now;
            wo.CompletedQuantity += dto.CompletedQuantity;
            wo.ActualStartDate ??= completedAt;
            wo.Status = "Completed";
            wo.ActualEndDate = completedAt;
            wo.UpdatedAt = completedAt;
            await _db.SaveChangesAsync(); await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        } catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderResponseDto> CancelAsync(int id)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try {
            var wo = await _db.WorkOrders.Include(x => x.Materials).FirstOrDefaultAsync(x => x.Id == id);
            if (wo == null) throw new BusinessException("找不到工單。", 404);
            if (wo.Status == "Cancelled") throw new BusinessException("工單已取消。", 409);
            if (wo.Status == "Completed") throw new BusinessException("已完工工單不可取消。", 409);

            foreach (var line in wo.Materials) {
                var returnQty = line.IssuedQuantity - line.ConsumedQuantity - line.ReturnedQuantity;
                if (returnQty <= 0) continue;
                var stock = await _db.MaterialStocks.FirstOrDefaultAsync(x => x.MaterialCode == line.MaterialCode);
                if (stock == null) throw new BusinessException($"找不到物料 {line.MaterialCode} 的庫存資料。", 409);
                stock.Quantity += returnQty; stock.UpdatedAt = DateTime.Now;
                line.ReturnedQuantity += returnQty; line.UpdatedAt = DateTime.Now;
                _db.MaterialTransactions.Add(new MaterialTransaction {
                    MaterialCode = line.MaterialCode, TransactionType = "IN",
                    Quantity = returnQty, TransactionDate = DateTime.Now,
                    Remark = $"工單取消退料：{wo.WorkOrderNo}", WorkOrderNo = wo.WorkOrderNo
                });
            }
            wo.Status = "Cancelled"; wo.UpdatedAt = DateTime.Now; wo.ActualEndDate = DateTime.Now;
            await _db.SaveChangesAsync(); await tx.CommitAsync();
            return Map(await Query().FirstAsync(x => x.Id == id));
        } catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<WorkOrderResponseDto> StartRoutingStepAsync(int workOrderId, int stepId)
    {
        var step = await _db.WorkOrderRoutingSteps.Include(x => x.WorkOrder)
            .FirstOrDefaultAsync(x => x.Id == stepId && x.WorkOrderId == workOrderId);
        if (step == null) throw new BusinessException("找不到工單製程站點。", 404);
        EnsureActive(step.WorkOrder);
        if (step.Status != "Pending") throw new BusinessException("只有待加工的製程才能開始。", 409);
        var previous = await _db.WorkOrderRoutingSteps
            .Where(x => x.WorkOrderId == workOrderId && x.Sequence < step.Sequence)
            .AnyAsync(x => x.Status != "Completed");
        if (previous) throw new BusinessException("前一站尚未完成，不可開始此製程。", 409);
        var anotherRunning = await _db.WorkOrderRoutingSteps
            .AnyAsync(x => x.WorkOrderId == workOrderId && x.Status == "InProgress");
        if (anotherRunning) throw new BusinessException("此工單已有製程正在加工。", 409);
        step.Status = "InProgress"; step.ActualStartDate = DateTime.Now;
        // 保留既有製程管理行為：單一站點開工不直接改變工單主檔狀態。
        step.WorkOrder.UpdatedAt = DateTime.Now;
        var dispatch = await _db.WorkOrderDispatches.FirstOrDefaultAsync(x => x.WorkOrderRoutingStepId == step.Id && x.Status == "已派工");
        if (dispatch != null) { dispatch.Status = "執行中"; dispatch.StartedAt = DateTime.Now; }
        await _db.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == workOrderId));
    }

    public async Task<WorkOrderResponseDto> CompleteRoutingStepAsync(int workOrderId, int stepId)
    {
        var step = await _db.WorkOrderRoutingSteps.Include(x => x.WorkOrder)
            .FirstOrDefaultAsync(x => x.Id == stepId && x.WorkOrderId == workOrderId);
        if (step == null) throw new BusinessException("找不到工單製程站點。", 404);
        EnsureActive(step.WorkOrder);
        if (step.Status != "InProgress") throw new BusinessException("只有加工中的製程才能完工。", 409);
        var activeDispatch = await _db.WorkOrderDispatches.FirstOrDefaultAsync(x => x.WorkOrderRoutingStepId == step.Id && x.Status == "執行中");
        if (activeDispatch != null)
        {
            var hasCompletedReport = await _db.ProductionWorkReports.AnyAsync(x => x.WorkOrderRoutingStepId == step.Id && x.Status == "已完成");
            if (!hasCompletedReport) throw new BusinessException("請先完成此製程站點的生產報工，再完成製程。", 409);
            activeDispatch.Status = "已完成";
            activeDispatch.CompletedAt = DateTime.Now;
        }
        step.Status = "Completed"; step.ActualEndDate = DateTime.Now;
        step.WorkOrder.UpdatedAt = DateTime.Now;
        var dispatch = await _db.WorkOrderDispatches.FirstOrDefaultAsync(x => x.WorkOrderRoutingStepId == step.Id && x.Status == "執行中");
        if (dispatch != null) { dispatch.Status = "已完成"; dispatch.CompletedAt = DateTime.Now; }
        await _db.SaveChangesAsync();
        return Map(await Query().FirstAsync(x => x.Id == workOrderId));
    }

    private async Task<string> GenerateWorkOrderNoAsync()
    {
        var prefix = $"WO{DateTime.Now:yyyyMMdd}-";
        var latestNo = await _db.WorkOrders
            .Where(x => x.WorkOrderNo.StartsWith(prefix))
            .OrderByDescending(x => x.WorkOrderNo)
            .Select(x => x.WorkOrderNo)
            .FirstOrDefaultAsync();

        var nextNumber = 1;
        if (!string.IsNullOrEmpty(latestNo))
        {
            var suffix = latestNo.Substring(prefix.Length);
            if (!int.TryParse(suffix, out var currentNumber))
                throw new BusinessException("今日工單流水號格式異常，無法產生新工單編號。", 409);
            nextNumber = currentNumber + 1;
        }

        return $"{prefix}{nextNumber:D4}";
    }

    private IQueryable<WorkOrder> Query() => _db.WorkOrders.AsNoTracking()
        .Include(x => x.Product).Include(x => x.Materials).ThenInclude(x => x.Material)
        .Include(x => x.RoutingSteps);

    private static void EnsureActive(WorkOrder? wo) {
        if (wo == null) throw new BusinessException("找不到工單。", 404);
        if (wo.Status is "Cancelled" or "Completed")
            throw new BusinessException("此工單狀態不可再執行此操作。", 409);
    }

    private static string WorkOrderStatusName(string status) => status switch
    {
        "Planned" => "未開工", "InProgress" => "生產中", "Completed" => "已完工", "Cancelled" => "已取消", _ => status
    };
    private static string RoutingStatusName(string status) => status switch
    {
        "Pending" => "待加工", "InProgress" => "加工中", "Completed" => "已完成", _ => status
    };

    private static WorkOrderResponseDto Map(WorkOrder x) => new() {
        Id=x.Id, WorkOrderNo=x.WorkOrderNo, ProductCode=x.ProductCode,
        ProductName=x.Product?.ProductName ?? "", PlannedQuantity=x.PlannedQuantity,
        CompletedQuantity=x.CompletedQuantity, Status=x.Status, StatusName=WorkOrderStatusName(x.Status),
        PlannedStartDate=x.PlannedStartDate, PlannedEndDate=x.PlannedEndDate,
        ActualStartDate=x.ActualStartDate, ActualEndDate=x.ActualEndDate, Remark=x.Remark,
        Materials=x.Materials.OrderBy(m=>m.MaterialCode).Select(m=>new WorkOrderMaterialDto {
            Id=m.Id, MaterialCode=m.MaterialCode, MaterialName=m.Material?.MaterialName ?? "",
            Unit=m.Material?.Unit ?? "", RequiredQuantity=m.RequiredQuantity,
            IssuedQuantity=m.IssuedQuantity, ConsumedQuantity=m.ConsumedQuantity,
            ReturnedQuantity=m.ReturnedQuantity
        }).ToList(),
        RoutingSteps=x.RoutingSteps.OrderBy(r=>r.Sequence).Select(r=>new WorkOrderRoutingStepDto {
            Id=r.Id, Sequence=r.Sequence, ProcessCode=r.ProcessCode, ProcessName=r.ProcessName,
            WorkstationCode=r.WorkstationCode, WorkstationName=r.WorkstationName,
            StandardTimeMinutes=r.StandardTimeMinutes, Status=r.Status, StatusName=RoutingStatusName(r.Status),
            ActualStartDate=r.ActualStartDate, ActualEndDate=r.ActualEndDate, Remark=r.Remark
        }).ToList()
    };
}
