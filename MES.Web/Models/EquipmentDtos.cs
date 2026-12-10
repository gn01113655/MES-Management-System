using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class EquipmentDto
{
    [Required, StringLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, StringLength(100)] public string EquipmentName { get; set; } = "";
    [Required, StringLength(50)] public string EquipmentType { get; set; } = "";
    [StringLength(100)] public string? Model { get; set; }
    [StringLength(100)] public string? Manufacturer { get; set; }
    [StringLength(100)] public string? SerialNumber { get; set; }
    [Required, StringLength(30)] public string WorkstationCode { get; set; } = "";
    public string WorkstationName { get; set; } = "";
    public string Status { get; set; } = "Idle";
    public DateTime? PurchaseDate { get; set; }
    [StringLength(500)] public string? Remark { get; set; }
}
