using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class WorkOrderRoutingStep
{
    [Key]
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    public int Sequence { get; set; }
    [Required, MaxLength(30)]
    public string ProcessCode { get; set; } = "";
    [Required, MaxLength(100)]
    public string ProcessName { get; set; } = "";
    [Required, MaxLength(30)]
    public string WorkstationCode { get; set; } = "";
    [Required, MaxLength(100)]
    public string WorkstationName { get; set; } = "";
    public decimal StandardTimeMinutes { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;
}
