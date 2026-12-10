namespace MES.Web.Models;

public class ProductionPerformanceDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int PlannedQuantity { get; set; }
    public int ReportedQuantity { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
    public decimal AchievementRate { get; set; }
    public decimal YieldRate { get; set; }
    public int WorkOrderCount { get; set; }
    public int CompletedWorkOrderCount { get; set; }
    public List<DailyProductionPointDto> DailyTrend { get; set; } = new();
    public List<ProductionWorkOrderRowDto> WorkOrders { get; set; } = new();
}
public class DailyProductionPointDto
{
    public DateTime Date { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
    public int TotalQuantity => GoodQuantity + DefectQuantity;
}
public class ProductionWorkOrderRowDto
{
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int PlannedQuantity { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
    public int ReportedQuantity => GoodQuantity + DefectQuantity;
    public string Status { get; set; } = "";
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
}
public class ProductionPerformanceViewModel
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ProductionPerformanceDto Summary { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
