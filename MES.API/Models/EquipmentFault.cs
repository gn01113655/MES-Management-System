using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;

/// <summary>設備故障通報與維修履歷。</summary>
public class EquipmentFault
{
    public int Id { get; set; }
    [Required, MaxLength(30)] public string FaultNo { get; set; } = "";
    [Required, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(30)] public string FaultCategory { get; set; } = "其他";
    [Required, MaxLength(20)] public string Severity { get; set; } = "一般";
    [Required, MaxLength(1000)] public string Description { get; set; } = "";
    [Required, MaxLength(100)] public string ReportedBy { get; set; } = "";
    public DateTime ReportedAt { get; set; } = DateTime.Now;
    [MaxLength(20)] public string Status { get; set; } = "待處理";
    [MaxLength(100)] public string? AssignedTo { get; set; }
    public DateTime? RepairStartedAt { get; set; }
    public DateTime? RepairedAt { get; set; }
    [MaxLength(1000)] public string? RootCause { get; set; }
    [MaxLength(2000)] public string? RepairAction { get; set; }
    public int? DowntimeMinutes { get; set; }
    public decimal? RepairCost { get; set; }
    [MaxLength(100)] public string? ClosedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Equipment Equipment { get; set; } = null!;
}
