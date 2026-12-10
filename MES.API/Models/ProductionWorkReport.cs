using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

/// <summary>現場製程報工主檔；與既有 ProductionReports 舊版報工資料分開保存。</summary>
public class ProductionWorkReport
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(30)] public string ReportNo { get; set; } = "";
    public int WorkOrderId { get; set; }
    public int WorkOrderRoutingStepId { get; set; }
    [Required, MaxLength(30)] public string WorkstationCode { get; set; } = "";
    [MaxLength(30)] public string? EquipmentCode { get; set; }
    [Required, MaxLength(50)] public string Operator { get; set; } = "";
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
    [Required, MaxLength(20)] public string Status { get; set; } = "作業中";
    [MaxLength(500)] public string? Remark { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;
    public WorkOrderRoutingStep WorkOrderRoutingStep { get; set; } = null!;
    public Workstation Workstation { get; set; } = null!;
    public Equipment? Equipment { get; set; }
    public ICollection<ProductionReportDefect> Defects { get; set; } = new List<ProductionReportDefect>();
}
