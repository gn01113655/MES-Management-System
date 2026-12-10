using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class InspectionSpecification {
 [Key] public int Id {get;set;}
 [Required] public string ProductCode {get;set;} = "";
 [Required,MaxLength(30)] public string ProcessCode {get;set;} = "";
 public int InspectionItemId {get;set;}
 public decimal? TargetValue {get;set;}
 public decimal? LowerLimit {get;set;}
 public decimal? UpperLimit {get;set;}
 public int SampleSize {get;set;} = 1;
 [MaxLength(100)] public string? InspectionFrequency {get;set;}
 public bool IsActive {get;set;} = true;
 public DateTime CreatedAt {get;set;} = DateTime.Now;
 public InspectionItem InspectionItem {get;set;} = null!;
 public Process Process {get;set;} = null!;
 public Product Product {get;set;} = null!;
}
