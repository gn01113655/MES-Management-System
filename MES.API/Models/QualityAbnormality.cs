using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class QualityAbnormality
{
    [Key] public int Id { get; set; }
    [Required, MaxLength(30)] public string AbnormalityNo { get; set; } = "";
    public int InspectionRecordId { get; set; }
    public int WorkOrderId { get; set; }
    public int WorkOrderRoutingStepId { get; set; }
    public int InspectionItemId { get; set; }
    [Required, MaxLength(500)] public string AbnormalityDescription { get; set; } = "";
    [Required, MaxLength(20)] public string Severity { get; set; } = "Minor";
    [Required, MaxLength(30)] public string Status { get; set; } = "Open";
    [Required, MaxLength(50)] public string ReportedBy { get; set; } = "";
    public DateTime ReportedAt { get; set; } = DateTime.Now;
    public DateTime? ClosedAt { get; set; }
    public InspectionRecord InspectionRecord { get; set; } = null!;
    public WorkOrder WorkOrder { get; set; } = null!;
    public WorkOrderRoutingStep WorkOrderRoutingStep { get; set; } = null!;
    public InspectionItem InspectionItem { get; set; } = null!;
    public ICollection<QualityAbnormalAction> Actions { get; set; } = new List<QualityAbnormalAction>();
    public ICollection<QualityReinspection> Reinspections { get; set; } = new List<QualityReinspection>();
}
