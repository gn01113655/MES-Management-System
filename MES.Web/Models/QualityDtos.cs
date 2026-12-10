using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class InspectionItemDto { public int Id{get;set;} [Required] public string ItemCode{get;set;}=""; [Required] public string ItemName{get;set;}=""; public string InspectionType{get;set;}="Numeric"; public string? Unit{get;set;} public string? Description{get;set;} public bool IsActive{get;set;}=true; }
public class InspectionSpecificationDto { public int Id{get;set;} public string ProductCode{get;set;}=""; public string ProcessCode{get;set;}=""; public int InspectionItemId{get;set;} public string? ItemName{get;set;} public string? ProcessName{get;set;} public decimal? TargetValue{get;set;} public decimal? LowerLimit{get;set;} public decimal? UpperLimit{get;set;} public int SampleSize{get;set;}=1; public string? InspectionFrequency{get;set;} public bool IsActive{get;set;}=true; }
public class InspectionRecordDto { public int Id{get;set;} public int WorkOrderId{get;set;} public string? WorkOrderNo{get;set;} public int WorkOrderRoutingStepId{get;set;} public string? ProcessName{get;set;} public string? ItemCode{get;set;} public string? ItemName{get;set;} public decimal? MeasuredValue{get;set;} public string InspectionResult{get;set;}=""; public string Inspector{get;set;}=""; public DateTime InspectedAt{get;set;} public string? Remark{get;set;} public decimal? TargetValueSnapshot{get;set;} public decimal? LowerLimitSnapshot{get;set;} public decimal? UpperLimitSnapshot{get;set;} public string? UnitSnapshot{get;set;} }
public class InspectionSpecificationSaveDto { public string ProductCode{get;set;}=""; public string ProcessCode{get;set;}=""; public int InspectionItemId{get;set;} public decimal? TargetValue{get;set;} public decimal? LowerLimit{get;set;} public decimal? UpperLimit{get;set;} public int SampleSize{get;set;}=1; public string? InspectionFrequency{get;set;} public bool IsActive{get;set;}=true; }
public class InspectionRecordCreateDto { public int WorkOrderId{get;set;} public int WorkOrderRoutingStepId{get;set;} public int InspectionSpecificationId{get;set;} public decimal? MeasuredValue{get;set;} public string? ManualResult{get;set;} public string Inspector{get;set;}=""; public string? Remark{get;set;} }


public class QualityAbnormalityDto
{
    public int Id { get; set; }
    public string AbnormalityNo { get; set; } = "";
    public int InspectionRecordId { get; set; }
    public int WorkOrderId { get; set; }
    public string? WorkOrderNo { get; set; }
    public int WorkOrderRoutingStepId { get; set; }
    public string? ProcessName { get; set; }
    public int InspectionItemId { get; set; }
    public string? ItemName { get; set; }
    public string? AbnormalityDescription { get; set; }
    public string Severity { get; set; } = "Minor";
    public string Status { get; set; } = "Open";
    public string? ReportedBy { get; set; }
    public DateTime ReportedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public InspectionRecordDto? InspectionRecord { get; set; }
    public List<QualityAbnormalityActionDto> Actions { get; set; } = [];
    public List<QualityReinspectionDto> Reinspections { get; set; } = [];
}

public class QualityAbnormalityActionDto
{
    public int Id { get; set; }
    public int QualityAbnormalityId { get; set; }
    public string ActionType { get; set; } = "";
    public string Description { get; set; } = "";
    public string? ResponsiblePerson { get; set; }
    public DateTime ActionDate { get; set; }
}

public class QualityReinspectionDto
{
    public int Id { get; set; }
    public int QualityAbnormalityId { get; set; }
    public string InspectionResult { get; set; } = "";
    public decimal? MeasuredValue { get; set; }
    public string Inspector { get; set; } = "";
    public DateTime InspectedAt { get; set; }
    public string? Remark { get; set; }
}

public class QualityAbnormalityStatusUpdateDto
{
    public string Status { get; set; } = "";
}

public class QualityAbnormalityActionCreateDto
{
    public string ActionType { get; set; } = "Corrective";
    public string Description { get; set; } = "";
    public string? ResponsiblePerson { get; set; }
}

public class QualityReinspectionCreateDto
{
    public string InspectionResult { get; set; } = "Pass";
    public decimal? MeasuredValue { get; set; }
    public string Inspector { get; set; } = "";
    public string? Remark { get; set; }
}
