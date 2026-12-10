using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class InspectionRecord {
 [Key] public int Id {get;set;}
 public int WorkOrderId {get;set;}
 public int WorkOrderRoutingStepId {get;set;}
 public int InspectionSpecificationId {get;set;}
 public int InspectionItemId {get;set;}
 public decimal? MeasuredValue {get;set;}
 [Required,MaxLength(20)] public string InspectionResult {get;set;} = "Pass";
 [Required,MaxLength(50)] public string Inspector {get;set;} = "";
 public DateTime InspectedAt {get;set;} = DateTime.Now;
 [MaxLength(500)] public string? Remark {get;set;}
 public decimal? TargetValueSnapshot {get;set;}
 public decimal? LowerLimitSnapshot {get;set;}
 public decimal? UpperLimitSnapshot {get;set;}
 [MaxLength(20)] public string? UnitSnapshot {get;set;}
 public DateTime CreatedAt {get;set;} = DateTime.Now;
 public WorkOrder WorkOrder {get;set;} = null!;
 public WorkOrderRoutingStep WorkOrderRoutingStep {get;set;} = null!;
 public InspectionSpecification InspectionSpecification {get;set;} = null!;
 public InspectionItem InspectionItem {get;set;} = null!;
}
