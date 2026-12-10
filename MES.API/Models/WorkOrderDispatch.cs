using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

/// <summary>工單製程派工紀錄；保留每次派工與取消歷程。</summary>
public class WorkOrderDispatch
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(30)] public string DispatchNo { get; set; } = "";
    public int WorkOrderId { get; set; }
    public int WorkOrderRoutingStepId { get; set; }
    [Required, MaxLength(30)] public string WorkstationCode { get; set; } = "";
    [MaxLength(30)] public string? EquipmentCode { get; set; }
    [Required, MaxLength(50)] public string Operator { get; set; } = "";
    public DateTime PlannedStartTime { get; set; }
    public DateTime PlannedEndTime { get; set; }
    [Required, MaxLength(20)] public string Status { get; set; } = "已派工";
    public DateTime DispatchedAt { get; set; } = DateTime.Now;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;
    public WorkOrderRoutingStep WorkOrderRoutingStep { get; set; } = null!;
    public Workstation Workstation { get; set; } = null!;
    public Equipment? Equipment { get; set; }
}
