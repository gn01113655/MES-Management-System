namespace MES.Web.Models;

public class InventoryAnalysisDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaterialCount { get; set; }
    public int LowStockCount { get; set; }
    public List<InventoryUnitSummaryDto> UnitSummaries { get; set; } = new();
    public int TransactionCount { get; set; }
    public decimal? InventoryValue { get; set; }
    public string InventoryValueStatus { get; set; } = "";
    public List<InventoryDailyTrendDto> DailyTrend { get; set; } = new();
    public List<InventoryMaterialRowDto> Materials { get; set; } = new();
    public List<LowStockMaterialDto> LowStockMaterials { get; set; } = new();
}
public class InventoryUnitSummaryDto
{
    public string Unit { get; set; } = "";
    public decimal OnHandQuantity { get; set; }
    public decimal SafetyStock { get; set; }
    public decimal InboundQuantity { get; set; }
    public decimal OutboundQuantity { get; set; }
    public decimal AdjustmentQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal ConsumedQuantity { get; set; }
    public decimal ReturnedQuantity { get; set; }
}
public class InventoryDailyTrendDto
{
    public DateTime Date { get; set; }
    public string Unit { get; set; } = "";
    public decimal InboundQuantity { get; set; }
    public decimal OutboundQuantity { get; set; }
    public decimal AdjustmentQuantity { get; set; }
}
public class InventoryMaterialRowDto
{
    public string MaterialCode { get; set; } = "";
    public string MaterialName { get; set; } = "";
    public string Specification { get; set; } = "";
    public string Unit { get; set; } = "";
    public string MaterialType { get; set; } = "";
    public decimal OnHandQuantity { get; set; }
    public decimal SafetyStock { get; set; }
    public decimal PeriodInboundQuantity { get; set; }
    public decimal PeriodOutboundQuantity { get; set; }
    public decimal PeriodAdjustmentQuantity { get; set; }
    public bool IsLowStock { get; set; }
}
public class LowStockMaterialDto
{
    public string MaterialCode { get; set; } = "";
    public string MaterialName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal OnHandQuantity { get; set; }
    public decimal SafetyStock { get; set; }
    public decimal ShortageQuantity { get; set; }
}
public class InventoryAnalysisViewModel
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public InventoryAnalysisDto Summary { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
