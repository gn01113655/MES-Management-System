using System.ComponentModel.DataAnnotations;
namespace MES.API.DTOs;
public class EquipmentMaintenanceDto
{
    public int Id { get; set; }
    [Required, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    public string? EquipmentName { get; set; }
    [Required, MaxLength(100)] public string MaintenanceName { get; set; } = "";
    [Required, MaxLength(20)] public string MaintenanceType { get; set; } = "定期保養";
    public DateTime PlannedDate { get; set; }
    [Range(0, 3650)] public int IntervalDays { get; set; } = 30;
    public string? AssignedTo { get; set; }
    public string Status { get; set; } = "待保養";
    public string? Description { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public string? ResultRemark { get; set; }
    public decimal? Cost { get; set; }
}
public class EquipmentMaintenanceCreateDto
{
    [Required, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(100)] public string MaintenanceName { get; set; } = "";
    [Required, MaxLength(20)] public string MaintenanceType { get; set; } = "定期保養";
    public DateTime PlannedDate { get; set; }
    [Range(0,3650)] public int IntervalDays { get; set; } = 30;
    public string? AssignedTo { get; set; }
    public string? Description { get; set; }
}
public class EquipmentMaintenanceCompleteDto
{
    [Required] public string CompletedBy { get; set; } = "";
    public string? ResultRemark { get; set; }
    [Range(0, 99999999)] public decimal? Cost { get; set; }
}
