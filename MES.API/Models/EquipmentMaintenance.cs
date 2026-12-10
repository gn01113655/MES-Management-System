using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class EquipmentMaintenance
{
    public int Id { get; set; }
    [Required, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(100)] public string MaintenanceName { get; set; } = "";
    [Required, MaxLength(20)] public string MaintenanceType { get; set; } = "定期保養";
    public DateTime PlannedDate { get; set; }
    public int IntervalDays { get; set; } = 30;
    [MaxLength(100)] public string? AssignedTo { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "待保養";
    [MaxLength(1000)] public string? Description { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    [MaxLength(100)] public string? CompletedBy { get; set; }
    [MaxLength(2000)] public string? ResultRemark { get; set; }
    public decimal? Cost { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Equipment Equipment { get; set; } = null!;
}
