namespace MES.API.DTOs;
public class WorkOrderAnalysisDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalOrders { get; set; }
    public int PlannedOrders { get; set; }
    public int InProgressOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int OverdueOrders { get; set; }
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public decimal CompletionRate { get; set; }
    public List<WorkOrderStatusRow> StatusSummary { get; set; } = new();
    public List<WorkOrderDetailRow> WorkOrders { get; set; } = new();
    public List<ProcessAnalysisRow> Processes { get; set; } = new();
    public List<WorkstationThroughputRow> Workstations { get; set; } = new();
}
public class WorkOrderStatusRow { public string Status { get; set; } = ""; public int Count { get; set; } }
public class WorkOrderDetailRow
{
    public string WorkOrderNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public decimal CompletionRate { get; set; }
    public string Status { get; set; } = "";
    public bool IsOverdue { get; set; }
}
public class ProcessAnalysisRow
{
    public string ProcessName { get; set; } = "";
    public int WorkOrderCount { get; set; }
    public int DispatchCount { get; set; }
    public int CompletedDispatchCount { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
    public decimal YieldRate { get; set; }
    public decimal AverageCycleMinutes { get; set; }
}
public class WorkstationThroughputRow
{
    public string WorkstationCode { get; set; } = "";
    public string WorkstationName { get; set; } = "";
    public int DispatchCount { get; set; }
    public int CompletedDispatchCount { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
}
