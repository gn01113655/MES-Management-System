namespace MES.Web.Models;

public class EquipmentAnalysisDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalPlannedHours { get; set; }
    public decimal TotalOperatingHours { get; set; }
    public decimal UtilizationRate { get; set; }
    public decimal FaultDowntimeHours { get; set; }
    public decimal MaintenanceDowntimeHours { get; set; }
    public int FaultCount { get; set; }
    public int CompletedRepairCount { get; set; }
    public decimal? MtbfHours { get; set; }
    public decimal? MttrHours { get; set; }
    public decimal TotalRepairCost { get; set; }
    public decimal TotalMaintenanceCost { get; set; }
    public decimal? OeeAvailabilityRate { get; set; }
    public decimal? OeePerformanceRate { get; set; }
    public bool OeePerformanceWarning { get; set; }
    public decimal? OeeQualityRate { get; set; }
    public decimal? OeeRate { get; set; }
    public string OeeDataStatus { get; set; } = "資料不足";
    public int MaintenanceCount { get; set; }
    public int CompletedMaintenanceCount { get; set; }
    public List<EquipmentAnalysisItemDto> Equipments { get; set; } = new();
}
public class EquipmentAnalysisItemDto
{
    public string EquipmentCode { get; set; } = "";
    public string EquipmentName { get; set; } = "";
    public string WorkstationCode { get; set; } = "";
    public string Status { get; set; } = "";
    public decimal PlannedHours { get; set; }
    public decimal OperatingHours { get; set; }
    public decimal UtilizationRate { get; set; }
    public decimal FaultDowntimeHours { get; set; }
    public int FaultCount { get; set; }
    public decimal RepairCost { get; set; }
    public decimal? OeeAvailabilityRate { get; set; }
    public decimal? OeePerformanceRate { get; set; }
    public bool OeePerformanceWarning { get; set; }
    public decimal? OeeQualityRate { get; set; }
    public decimal? OeeRate { get; set; }
    public string OeeDataStatus { get; set; } = "資料不足";
    public int MaintenanceCount { get; set; }
    public int CompletedMaintenanceCount { get; set; }
}
public class EquipmentAnalysisViewModel
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? EquipmentCode { get; set; }
    public List<EquipmentDto> EquipmentOptions { get; set; } = new();
    public EquipmentAnalysisDto Summary { get; set; } = new();
}
