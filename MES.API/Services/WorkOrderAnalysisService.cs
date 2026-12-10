using MES.API.Data;
using MES.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;
public class WorkOrderAnalysisService
{
    private readonly MESDbContext _db;
    public WorkOrderAnalysisService(MESDbContext db) => _db = db;

    public async Task<WorkOrderAnalysisDto> GetAsync(DateTime startDate, DateTime endDate)
    {
        var start = startDate.Date;
        var endExclusive = endDate.Date.AddDays(1);
        var now = DateTime.Now;

        // 工單清單與工單狀態統計：依工單建立時間篩選。
        var orders = await _db.WorkOrders.AsNoTracking()
            .Where(x => x.CreatedAt >= start && x.CreatedAt < endExclusive)
            .Select(x => new {
                x.WorkOrderNo, x.ProductCode, ProductName = x.Product.ProductName,
                x.PlannedStartDate, x.PlannedEndDate, x.ActualStartDate, x.ActualEndDate,
                x.PlannedQuantity, x.CompletedQuantity, x.Status
            }).ToListAsync();

        // 製程派工：獨立依派工時間篩選，不再受工單建立日期限制。
        var dispatches = await _db.WorkOrderDispatches.AsNoTracking()
            .Where(x => x.DispatchedAt >= start && x.DispatchedAt < endExclusive)
            .Select(x => new {
                x.WorkOrderId, x.WorkOrderRoutingStepId, x.WorkstationCode, x.Status,
                x.StartedAt, x.CompletedAt,
                ProcessName = x.WorkOrderRoutingStep.ProcessName,
                WorkstationName = x.Workstation.WorkstationName
            }).ToListAsync();

        // 生產報工：獨立依報工開始時間篩選，避免跨月/跨期工單漏算當期生產。
        var reports = await _db.ProductionWorkReports.AsNoTracking()
            .Where(x => x.StartTime >= start && x.StartTime < endExclusive)
            .Select(x => new {
                x.WorkOrderId, x.WorkOrderRoutingStepId, x.WorkstationCode,
                x.GoodQuantity, x.DefectQuantity, x.StartTime, x.EndTime,
                ProcessName = x.WorkOrderRoutingStep.ProcessName,
                WorkstationName = x.Workstation.WorkstationName, x.Status
            }).ToListAsync();

        var result = new WorkOrderAnalysisDto { StartDate = start, EndDate = endDate.Date };
        result.TotalOrders = orders.Count;
        result.PlannedOrders = orders.Count(x => x.Status == "Planned" || x.Status == "待生產");
        result.InProgressOrders = orders.Count(x => x.Status == "InProgress" || x.Status == "生產中");
        result.CompletedOrders = orders.Count(x => x.Status == "Completed" || x.Status == "已完工");
        result.CancelledOrders = orders.Count(x => x.Status == "Cancelled" || x.Status == "已取消");
        result.OverdueOrders = orders.Count(x => x.Status != "Completed" && x.Status != "已完工" &&
            x.Status != "Cancelled" && x.Status != "已取消" && x.PlannedEndDate < now);
        result.PlannedQuantity = orders.Sum(x => x.PlannedQuantity);
        result.CompletedQuantity = orders.Sum(x => x.CompletedQuantity);
        result.CompletionRate = result.PlannedQuantity > 0
            ? (decimal)result.CompletedQuantity / result.PlannedQuantity * 100 : 0;
        result.StatusSummary = orders.GroupBy(x => x.Status)
            .Select(g => new WorkOrderStatusRow { Status = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ToList();
        result.WorkOrders = orders.OrderByDescending(x => x.PlannedEndDate).Select(x => new WorkOrderDetailRow {
            WorkOrderNo=x.WorkOrderNo, ProductCode=x.ProductCode, ProductName=x.ProductName,
            PlannedStartDate=x.PlannedStartDate, PlannedEndDate=x.PlannedEndDate,
            ActualStartDate=x.ActualStartDate, ActualEndDate=x.ActualEndDate,
            PlannedQuantity=x.PlannedQuantity, CompletedQuantity=x.CompletedQuantity,
            CompletionRate=x.PlannedQuantity > 0 ? (decimal)x.CompletedQuantity/x.PlannedQuantity*100 : 0,
            Status=x.Status, IsOverdue=x.Status!="Completed" && x.Status!="已完工" &&
                x.Status!="Cancelled" && x.Status!="已取消" && x.PlannedEndDate<now
        }).ToList();

        // 製程統計以當期有報工或派工事件的製程為集合；WorkOrderCount 計算不同工單數。
        var processNames = reports.Select(x => x.ProcessName)
            .Union(dispatches.Select(x => x.ProcessName)).Distinct().ToList();
        result.Processes = processNames.Select(processName => {
            var processReports = reports.Where(x => x.ProcessName == processName).ToList();
            var processDispatches = dispatches.Where(x => x.ProcessName == processName).ToList();
            var totalQty = processReports.Sum(x => x.GoodQuantity + x.DefectQuantity);
            var durations = processReports.Where(x => x.EndTime.HasValue && x.EndTime > x.StartTime)
                .Select(x => (decimal)(x.EndTime!.Value - x.StartTime).TotalMinutes).ToList();
            return new ProcessAnalysisRow {
                ProcessName = processName,
                WorkOrderCount = processReports.Select(x => x.WorkOrderId)
                    .Union(processDispatches.Select(x => x.WorkOrderId)).Distinct().Count(),
                DispatchCount = processDispatches.Count,
                CompletedDispatchCount = processDispatches.Count(x =>
                    x.CompletedAt.HasValue || x.Status == "已完成" || x.Status == "Completed"),
                GoodQuantity = processReports.Sum(x => x.GoodQuantity),
                DefectQuantity = processReports.Sum(x => x.DefectQuantity),
                YieldRate = totalQty > 0
                    ? (decimal)processReports.Sum(x => x.GoodQuantity) / totalQty * 100 : 0,
                AverageCycleMinutes = durations.Count > 0 ? durations.Average() : 0
            };
        }).OrderBy(x => x.ProcessName).ToList();

        // 工作站統計同樣以當期報工或派工事件為準，避免只有派工、尚未報工的站點被排除。
        var workstationKeys = reports.Select(x => new { x.WorkstationCode, x.WorkstationName })
            .Union(dispatches.Select(x => new { x.WorkstationCode, x.WorkstationName }))
            .ToList();
        result.Workstations = workstationKeys.Select(key => {
            var stationReports = reports.Where(x => x.WorkstationCode == key.WorkstationCode).ToList();
            var stationDispatches = dispatches.Where(x => x.WorkstationCode == key.WorkstationCode).ToList();
            return new WorkstationThroughputRow {
                WorkstationCode = key.WorkstationCode, WorkstationName = key.WorkstationName,
                DispatchCount = stationDispatches.Count,
                CompletedDispatchCount = stationDispatches.Count(x =>
                    x.CompletedAt.HasValue || x.Status == "已完成" || x.Status == "Completed"),
                GoodQuantity = stationReports.Sum(x => x.GoodQuantity),
                DefectQuantity = stationReports.Sum(x => x.DefectQuantity)
            };
        }).OrderByDescending(x => x.GoodQuantity).ToList();

        return result;
    }
}
