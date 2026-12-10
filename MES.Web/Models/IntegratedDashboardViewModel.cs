namespace MES.Web.Models;
public class IntegratedDashboardViewModel
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ProductionPerformanceDto Production { get; set; } = new();
    public QualityAnalysisDto Quality { get; set; } = new();
    public EquipmentAnalysisDto Equipment { get; set; } = new();
    public InventoryAnalysisDto Inventory { get; set; } = new();
    public WorkOrderAnalysisDto WorkOrders { get; set; } = new();

    // 明確區分「查詢結果為 0」與「模組資料未成功載入」。
    public bool ProductionLoaded { get; set; }
    public bool QualityLoaded { get; set; }
    public bool EquipmentLoaded { get; set; }
    public bool InventoryLoaded { get; set; }
    public bool WorkOrdersLoaded { get; set; }
    public List<string> Warnings { get; set; } = new();
    public bool HasWarnings => Warnings.Count > 0;
}
