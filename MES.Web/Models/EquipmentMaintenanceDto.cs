using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class EquipmentMaintenanceDto
{
 public int Id {get;set;} public string EquipmentCode {get;set;}=""; public string? EquipmentName {get;set;}
 [Required,MaxLength(100)] public string MaintenanceName {get;set;}=""; public string MaintenanceType {get;set;}="定期保養";
 [DataType(DataType.Date)] public DateTime PlannedDate {get;set;}=DateTime.Today.AddDays(1);
 [Range(0,3650)] public int IntervalDays {get;set;}=30; public string? AssignedTo {get;set;} public string Status {get;set;}="待保養";
 public string? Description {get;set;} public DateTime? StartedAt {get;set;} public DateTime? CompletedAt {get;set;} public string? CompletedBy {get;set;} public string? ResultRemark {get;set;} public decimal? Cost {get;set;}
}
public class EquipmentMaintenanceCompleteViewModel { [Required] public string CompletedBy {get;set;}=""; public string? ResultRemark {get;set;} [Range(0,99999999)] public decimal? Cost {get;set;} }
