using MES.API.Data;
using MES.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

/// <summary>
/// 生產績效報表。只統計已完成的現場報工，避免把尚未結案的報工數量當成正式產出。
/// 計畫量以查詢期間內排程涵蓋的工單計畫量計算；達成率以期間報工總數/期間工單計畫量計算。
/// </summary>
public class ReportingService
{
    private readonly MESDbContext _db;
    public ReportingService(MESDbContext db) => _db = db;

    public async Task<ProductionPerformanceDto> GetProductionAsync(DateTime start, DateTime end)
    {
        var endExclusive = end.Date.AddDays(1);

        var workOrders = await _db.WorkOrders.AsNoTracking()
            .Where(w => w.PlannedStartDate < endExclusive && w.PlannedEndDate >= start.Date)
            .Select(w => new ProductionWorkOrderRowDto
            {
                WorkOrderId = w.Id,
                WorkOrderNo = w.WorkOrderNo,
                ProductCode = w.ProductCode,
                ProductName = w.Product.ProductName,
                PlannedQuantity = w.PlannedQuantity,
                Status = w.Status,
                PlannedEndDate = w.PlannedEndDate,
                ActualEndDate = w.ActualEndDate
            }).ToListAsync();

        var reports = await _db.ProductionWorkReports.AsNoTracking()
            .Where(r => r.Status == "已完成" && r.EndTime >= start.Date && r.EndTime < endExclusive)
            .Select(r => new
            {
                r.WorkOrderId,
                EndTime = r.EndTime!.Value,
                r.GoodQuantity,
                r.DefectQuantity
            }).ToListAsync();

        var totalsByOrder = reports.GroupBy(r => r.WorkOrderId).ToDictionary(
            g => g.Key,
            g => new { Good = g.Sum(x => x.GoodQuantity), Defect = g.Sum(x => x.DefectQuantity) });

        foreach (var row in workOrders)
        {
            if (totalsByOrder.TryGetValue(row.WorkOrderId, out var total))
            {
                row.GoodQuantity = total.Good;
                row.DefectQuantity = total.Defect;
            }
        }

        var good = reports.Sum(x => x.GoodQuantity);
        var defect = reports.Sum(x => x.DefectQuantity);
        var reported = good + defect;
        var planned = workOrders.Sum(x => x.PlannedQuantity);

        var daily = reports.GroupBy(x => x.EndTime.Date).OrderBy(g => g.Key)
            .Select(g => new DailyProductionPointDto
            {
                Date = g.Key,
                GoodQuantity = g.Sum(x => x.GoodQuantity),
                DefectQuantity = g.Sum(x => x.DefectQuantity)
            }).ToList();

        return new ProductionPerformanceDto
        {
            StartDate = start.Date,
            EndDate = end.Date,
            PlannedQuantity = planned,
            ReportedQuantity = reported,
            GoodQuantity = good,
            DefectQuantity = defect,
            AchievementRate = planned > 0 ? Math.Round((decimal)reported / planned * 100, 2) : 0,
            YieldRate = reported > 0 ? Math.Round((decimal)good / reported * 100, 2) : 0,
            WorkOrderCount = workOrders.Count,
            CompletedWorkOrderCount = workOrders.Count(x => x.Status == "Completed"),
            DailyTrend = daily,
            WorkOrders = workOrders.OrderByDescending(x => x.PlannedEndDate).ThenBy(x => x.WorkOrderNo).ToList()
        };
    }
}
