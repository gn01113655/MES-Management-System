using MES.API.Data;
using MES.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Services;

/// <summary>
/// 設備績效分析。稼動率以派工預計工時為分母；OEE 以派工工時、製程標準工時與完成報工數估算。
/// 若缺少可計算 OEE 的任一必要資料，OEE 回傳 null 並說明資料不足，不以 0 假裝實際績效。
/// </summary>
public class EquipmentAnalysisService
{
    private readonly MESDbContext _db;
    public EquipmentAnalysisService(MESDbContext db) => _db = db;

    public async Task<EquipmentAnalysisResponseDto> GetAsync(DateTime startDate, DateTime endDate, string? equipmentCode)
    {
        var from = startDate.Date;
        var toExclusive = endDate.Date.AddDays(1);
        if (toExclusive <= from) throw new ArgumentException("結束日期不可早於開始日期。");

        var equipmentQuery = _db.Equipments.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(equipmentCode))
            equipmentQuery = equipmentQuery.Where(x => x.EquipmentCode == equipmentCode);
        var equipments = await equipmentQuery.OrderBy(x => x.EquipmentCode).ToListAsync();
        var codes = equipments.Select(x => x.EquipmentCode).ToList();

        var dispatches = await _db.WorkOrderDispatches.AsNoTracking()
            .Where(x => x.EquipmentCode != null && codes.Contains(x.EquipmentCode)
                && x.Status != "已取消"
                && ((x.PlannedStartTime < toExclusive && x.PlannedEndTime > from)
                    || (x.StartedAt != null && x.StartedAt < toExclusive
                        && (x.CompletedAt == null || x.CompletedAt > from))))
            .ToListAsync();

        var faults = await _db.EquipmentFaults.AsNoTracking()
            .Where(x => codes.Contains(x.EquipmentCode) && x.ReportedAt >= from && x.ReportedAt < toExclusive)
            .ToListAsync();

        var maintenance = await _db.EquipmentMaintenances.AsNoTracking()
            .Where(x => codes.Contains(x.EquipmentCode)
                && ((x.PlannedDate >= from && x.PlannedDate < toExclusive)
                    || (x.StartedAt != null && x.StartedAt < toExclusive
                        && (x.CompletedAt == null || x.CompletedAt > from))))
            .ToListAsync();

        var productionReports = await _db.ProductionWorkReports.AsNoTracking()
            .Where(x => x.EquipmentCode != null && codes.Contains(x.EquipmentCode)
                && x.Status == "已完成" && x.EndTime != null
                && x.EndTime >= from && x.EndTime < toExclusive)
            .Select(x => new
            {
                EquipmentCode = x.EquipmentCode!,
                x.GoodQuantity,
                x.DefectQuantity,
                StandardTimeMinutes = x.WorkOrderRoutingStep.StandardTimeMinutes
            }).ToListAsync();

        var now = DateTime.Now;
        static decimal Hours(DateTime start, DateTime end) => Math.Max(0, (decimal)(end - start).TotalHours);
        decimal OverlapHours(DateTime start, DateTime end)
        {
            var s = start < from ? from : start;
            var e = end > toExclusive ? toExclusive : end;
            return e > s ? Hours(s, e) : 0m;
        }

        var result = new EquipmentAnalysisResponseDto
        {
            StartDate = from,
            EndDate = toExclusive.AddDays(-1)
        };

        decimal totalIdealHours = 0m;
        decimal eligiblePlannedHours = 0m;
        decimal eligibleOperatingHours = 0m;
        int totalReportedQuantity = 0;
        int totalGoodQuantity = 0;

        foreach (var equipment in equipments)
        {
            var rows = dispatches.Where(x => x.EquipmentCode == equipment.EquipmentCode).ToList();
            var planned = rows.Sum(x => OverlapHours(x.PlannedStartTime, x.PlannedEndTime));
            var operating = rows.Where(x => x.StartedAt.HasValue)
                .Sum(x => OverlapHours(x.StartedAt!.Value, x.CompletedAt ?? now));
            var equipmentFaults = faults.Where(x => x.EquipmentCode == equipment.EquipmentCode).ToList();
            var equipmentMaintenance = maintenance.Where(x => x.EquipmentCode == equipment.EquipmentCode).ToList();
            var downtime = equipmentFaults.Sum(x => (decimal)(x.DowntimeMinutes ?? 0)) / 60m;
            var cost = equipmentFaults.Sum(x => x.RepairCost ?? 0m);
            var reports = productionReports.Where(x => x.EquipmentCode == equipment.EquipmentCode).ToList();
            var good = reports.Sum(x => x.GoodQuantity);
            var defect = reports.Sum(x => x.DefectQuantity);
            var quantity = good + defect;
            var idealHours = reports.Sum(x => x.StandardTimeMinutes > 0
                ? x.StandardTimeMinutes * (x.GoodQuantity + x.DefectQuantity) / 60m : 0m);
            var hasStandardTime = reports.Count > 0 && reports.All(x => x.StandardTimeMinutes > 0);
            var hasOeeData = planned > 0 && operating > 0 && quantity > 0 && hasStandardTime && idealHours > 0;

            decimal? availability = hasOeeData ? Math.Round(operating / planned * 100m, 2) : null;
            decimal? performance = hasOeeData ? Math.Round(idealHours / operating * 100m, 2) : null;
            decimal? quality = hasOeeData ? Math.Round((decimal)good / quantity * 100m, 2) : null;
            decimal? oee = hasOeeData
                ? Math.Round((availability!.Value / 100m) * (performance!.Value / 100m) * (quality!.Value / 100m) * 100m, 2)
                : null;

            if (hasOeeData)
            {
                totalIdealHours += idealHours;
                eligiblePlannedHours += planned;
                eligibleOperatingHours += operating;
                totalReportedQuantity += quantity;
                totalGoodQuantity += good;
            }

            result.Equipments.Add(new EquipmentAnalysisItemDto
            {
                EquipmentCode = equipment.EquipmentCode,
                EquipmentName = equipment.EquipmentName,
                WorkstationCode = equipment.WorkstationCode,
                Status = equipment.Status,
                PlannedHours = Math.Round(planned, 2),
                OperatingHours = Math.Round(operating, 2),
                UtilizationRate = planned > 0 ? Math.Round(operating / planned * 100m, 2) : 0m,
                FaultDowntimeHours = Math.Round(downtime, 2),
                FaultCount = equipmentFaults.Count,
                RepairCost = cost,
                OeeAvailabilityRate = availability,
                OeePerformanceRate = performance,
                OeePerformanceWarning = performance.HasValue && performance.Value > 100m,
                OeeQualityRate = quality,
                OeeRate = oee,
                OeeDataStatus = hasOeeData ? "可計算（依標準工時估算）" : "資料不足（需派工工時、完成報工與標準工時）",
                MaintenanceCount = equipmentMaintenance.Count,
                CompletedMaintenanceCount = equipmentMaintenance.Count(x => x.Status == "已完成")
            });
        }

        var plannedTotal = result.Equipments.Sum(x => x.PlannedHours);
        var operatingTotal = result.Equipments.Sum(x => x.OperatingHours);
        var completedFaults = faults.Where(x => x.Status == "已完成" && x.RepairedAt != null).ToList();
        var maintenanceDowntime = maintenance.Where(x => x.StartedAt != null)
            .Sum(x => OverlapHours(x.StartedAt!.Value, x.CompletedAt ?? now));

        result.TotalPlannedHours = Math.Round(plannedTotal, 2);
        result.TotalOperatingHours = Math.Round(operatingTotal, 2);
        result.UtilizationRate = plannedTotal > 0 ? Math.Round(operatingTotal / plannedTotal * 100m, 2) : 0m;
        result.FaultDowntimeHours = Math.Round(faults.Sum(x => (decimal)(x.DowntimeMinutes ?? 0)) / 60m, 2);
        result.MaintenanceDowntimeHours = Math.Round(maintenanceDowntime, 2);
        result.FaultCount = faults.Count;
        result.CompletedRepairCount = completedFaults.Count;
        result.MtbfHours = faults.Count > 0 ? Math.Round(operatingTotal / faults.Count, 2) : null;
        result.MttrHours = completedFaults.Count > 0
            ? Math.Round(completedFaults.Sum(x => (decimal)(x.DowntimeMinutes ?? 0)) / 60m / completedFaults.Count, 2)
            : null;
        result.TotalRepairCost = faults.Sum(x => x.RepairCost ?? 0m);
        result.TotalMaintenanceCost = maintenance.Where(x => x.CompletedAt >= from && x.CompletedAt < toExclusive).Sum(x => x.Cost ?? 0m);
        result.MaintenanceCount = maintenance.Count;
        result.CompletedMaintenanceCount = maintenance.Count(x => x.Status == "已完成");

        var eligibleEquipments = result.Equipments.Where(x => x.OeeRate.HasValue).ToList();
        if (eligibleEquipments.Any() && eligiblePlannedHours > 0 && eligibleOperatingHours > 0 && totalReportedQuantity > 0)
        {
            result.OeeAvailabilityRate = Math.Round(eligibleOperatingHours / eligiblePlannedHours * 100m, 2);
            result.OeePerformanceRate = Math.Round(totalIdealHours / eligibleOperatingHours * 100m, 2);
            result.OeePerformanceWarning = result.OeePerformanceRate.Value > 100m;
            result.OeeQualityRate = Math.Round((decimal)totalGoodQuantity / totalReportedQuantity * 100m, 2);
            result.OeeRate = Math.Round(result.OeeAvailabilityRate.Value / 100m
                * result.OeePerformanceRate.Value / 100m * result.OeeQualityRate.Value, 2);
            result.OeeDataStatus = "依具備完整資料的設備彙總估算；請同時查看設備明細";
        }
        else
        {
            result.OeeDataStatus = "資料不足：目前區間未具備完整的派工工時、完成報工數量及製程標準工時";
        }

        return result;
    }
}
