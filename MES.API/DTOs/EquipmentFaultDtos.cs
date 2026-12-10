using System.ComponentModel.DataAnnotations;
namespace MES.API.DTOs;
public class EquipmentFaultDto
{
    public int Id { get; set; } public string FaultNo { get; set; } = "";
    public string EquipmentCode { get; set; } = ""; public string? EquipmentName { get; set; }
    public string FaultCategory { get; set; } = ""; public string Severity { get; set; } = "";
    public string Description { get; set; } = ""; public string ReportedBy { get; set; } = "";
    public DateTime ReportedAt { get; set; } public string Status { get; set; } = "";
    public string? AssignedTo { get; set; } public DateTime? RepairStartedAt { get; set; }
    public DateTime? RepairedAt { get; set; } public string? RootCause { get; set; }
    public string? RepairAction { get; set; } public int? DowntimeMinutes { get; set; }
    public decimal? RepairCost { get; set; } public string? ClosedBy { get; set; }
}
public class EquipmentFaultCreateDto
{
    [Required, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(30)] public string FaultCategory { get; set; } = "其他";
    [Required, MaxLength(20)] public string Severity { get; set; } = "一般";
    [Required, MaxLength(1000)] public string Description { get; set; } = "";
    [Required, MaxLength(100)] public string ReportedBy { get; set; } = "";
}
public class EquipmentFaultStartDto { [Required, MaxLength(100)] public string AssignedTo { get; set; } = ""; }
public class EquipmentFaultCompleteDto
{
    [MaxLength(1000)] public string? RootCause { get; set; }
    [Required, MaxLength(2000)] public string RepairAction { get; set; } = "";
    [Range(0, 525600)] public int DowntimeMinutes { get; set; }
    [Range(0, 99999999)] public decimal RepairCost { get; set; }
    [Required, MaxLength(100)] public string ClosedBy { get; set; } = "";
}
