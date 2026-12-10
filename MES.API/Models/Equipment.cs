using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

/// <summary>設備主檔；設備隸屬一個工作站，供派工與報工追蹤。</summary>
public class Equipment
{
    [Key, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(100)] public string EquipmentName { get; set; } = "";
    [Required, MaxLength(50)] public string EquipmentType { get; set; } = "";
    [MaxLength(100)] public string? Model { get; set; }
    [MaxLength(100)] public string? Manufacturer { get; set; }
    [MaxLength(100)] public string? SerialNumber { get; set; }
    [Required, MaxLength(30)] public string WorkstationCode { get; set; } = "";
    [Required, MaxLength(20)] public string Status { get; set; } = "Idle"; // Idle / Running / Maintenance / Disabled
    public DateTime? PurchaseDate { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public Workstation Workstation { get; set; } = null!;
}
