using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs;

public class EquipmentSaveDto
{
    [Required, MaxLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(100)] public string EquipmentName { get; set; } = "";
    [Required, MaxLength(50)] public string EquipmentType { get; set; } = "";
    [MaxLength(100)] public string? Model { get; set; }
    [MaxLength(100)] public string? Manufacturer { get; set; }
    [MaxLength(100)] public string? SerialNumber { get; set; }
    [Required, MaxLength(30)] public string WorkstationCode { get; set; } = "";
    [MaxLength(20)] public string Status { get; set; } = "Idle";
    public DateTime? PurchaseDate { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}

public class EquipmentDto : EquipmentSaveDto
{
    public string WorkstationName { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class EquipmentStatusDto
{
    [Required] public string Status { get; set; } = "";
}
