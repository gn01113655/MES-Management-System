using MES.API.Data;
using MES.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

/// <summary>
/// 品質報表統計來源：IPQC InspectionRecords、品質異常 QualityAbnormalities、複驗 QualityReinspections，
/// 以及現場報工不良原因 ProductionReportDefects。各指標分別標示統計口徑，不混用檢驗良率與製造良率。
/// </summary>
public class QualityAnalysisService
{
    private readonly MESDbContext _db;
    public QualityAnalysisService(MESDbContext db) => _db = db;

    public async Task<QualityAnalysisDto> GetAsync(DateTime start, DateTime end)
    {
        var endExclusive = end.Date.AddDays(1);
        var inspections = await _db.InspectionRecords.AsNoTracking()
            .Include(x => x.WorkOrder).ThenInclude(x => x.Product)
            .Include(x => x.WorkOrderRoutingStep)
            .Include(x => x.InspectionItem)
            .Where(x => x.InspectedAt >= start.Date && x.InspectedAt < endExclusive)
            .Select(x => new
            {
                x.InspectedAt, x.InspectionResult,
                ProductCode = x.WorkOrder.ProductCode,
                ProductName = x.WorkOrder.Product.ProductName,
                ProcessCode = x.WorkOrderRoutingStep.ProcessCode,
                ProcessName = x.WorkOrderRoutingStep.ProcessName
            }).ToListAsync();

        var abnormalities = await _db.QualityAbnormalities.AsNoTracking()
            .Include(x => x.WorkOrder)
            .Include(x => x.WorkOrderRoutingStep)
            .Include(x => x.InspectionItem)
            .Include(x => x.Reinspections)
            .Where(x => x.ReportedAt >= start.Date && x.ReportedAt < endExclusive)
            .ToListAsync();

        var defects = await _db.ProductionReportDefects.AsNoTracking()
            .Include(x => x.ProductionWorkReport)
            .Where(x => x.ProductionWorkReport.EndTime != null &&
                        x.ProductionWorkReport.EndTime >= start.Date &&
                        x.ProductionWorkReport.EndTime < endExclusive &&
                        x.ProductionWorkReport.Status == "已完成")
            .Select(x => new { x.DefectCode, x.DefectName, x.DefectQuantity })
            .ToListAsync();

        int pass = inspections.Count(x => x.InspectionResult == "Pass");
        int fail = inspections.Count(x => x.InspectionResult == "Fail");
        var validInspectionCount = pass + fail;

        var products = inspections.GroupBy(x => new { x.ProductCode, x.ProductName })
            .Select(g =>
            {
                var p = g.Count(x => x.InspectionResult == "Pass");
                var f = g.Count(x => x.InspectionResult == "Fail");
                return new QualityGroupDto { Code = g.Key.ProductCode, Name = g.Key.ProductName,
                    InspectionCount = p + f, PassCount = p, FailCount = f,
                    PassRate = p + f > 0 ? Math.Round((decimal)p / (p + f) * 100, 2) : 0 };
            }).OrderBy(x => x.PassRate).ToList();

        var processes = inspections.GroupBy(x => new { x.ProcessCode, x.ProcessName })
            .Select(g =>
            {
                var p = g.Count(x => x.InspectionResult == "Pass");
                var f = g.Count(x => x.InspectionResult == "Fail");
                return new QualityGroupDto { Code = g.Key.ProcessCode, Name = g.Key.ProcessName,
                    InspectionCount = p + f, PassCount = p, FailCount = f,
                    PassRate = p + f > 0 ? Math.Round((decimal)p / (p + f) * 100, 2) : 0 };
            }).OrderBy(x => x.PassRate).ToList();

        var daily = inspections.Where(x => x.InspectionResult == "Pass" || x.InspectionResult == "Fail")
            .GroupBy(x => x.InspectedAt.Date).OrderBy(g => g.Key)
            .Select(g => new DailyInspectionDto { Date = g.Key,
                PassCount = g.Count(x => x.InspectionResult == "Pass"),
                FailCount = g.Count(x => x.InspectionResult == "Fail") }).ToList();

        var pareto = defects.GroupBy(x => new { x.DefectCode, x.DefectName })
            .Select(g => new DefectParetoDto { DefectCode = g.Key.DefectCode,
                DefectName = g.Key.DefectName, Quantity = g.Sum(x => x.DefectQuantity) })
            .OrderByDescending(x => x.Quantity).ToList();

        var abnormalityRows = abnormalities.OrderByDescending(x => x.ReportedAt).Select(x =>
        {
            var latest = x.Reinspections.OrderByDescending(r => r.InspectedAt).FirstOrDefault();
            return new QualityAbnormalityRowDto
            {
                AbnormalityNo = x.AbnormalityNo, WorkOrderNo = x.WorkOrder.WorkOrderNo,
                ProductCode = x.WorkOrder.ProductCode, ProcessName = x.WorkOrderRoutingStep.ProcessName,
                InspectionItemName = x.InspectionItem.ItemName, Severity = x.Severity, Status = x.Status,
                ReportedAt = x.ReportedAt, ReinspectionCount = x.Reinspections.Count,
                LatestReinspectionResult = latest?.InspectionResult
            };
        }).ToList();

        var reinspections = abnormalities.SelectMany(x => x.Reinspections).ToList();

        return new QualityAnalysisDto
        {
            StartDate = start.Date, EndDate = end.Date,
            InspectionCount = validInspectionCount, PassCount = pass, FailCount = fail,
            PassRate = validInspectionCount > 0 ? Math.Round((decimal)pass / validInspectionCount * 100, 2) : 0,
            AbnormalityCount = abnormalities.Count,
            OpenAbnormalityCount = abnormalities.Count(x => x.Status != "Closed"),
            ClosedAbnormalityCount = abnormalities.Count(x => x.Status == "Closed"),
            ReinspectionCount = reinspections.Count,
            ReinspectionPassCount = reinspections.Count(x => x.InspectionResult == "Pass"),
            ProductAnalysis = products, ProcessAnalysis = processes, DailyTrend = daily,
            DefectPareto = pareto, Abnormalities = abnormalityRows
        };
    }
}
