using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class InspectionItem {
 [Key] public int Id {get;set;}
 [Required,MaxLength(30)] public string ItemCode {get;set;} = "";
 [Required,MaxLength(100)] public string ItemName {get;set;} = "";
 [Required,MaxLength(20)] public string InspectionType {get;set;} = "Numeric";
 [MaxLength(20)] public string? Unit {get;set;}
 [MaxLength(500)] public string? Description {get;set;}
 public bool IsActive {get;set;} = true;
 public DateTime CreatedAt {get;set;} = DateTime.Now;
}
