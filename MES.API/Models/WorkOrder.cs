using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class WorkOrder
{
    [Key]
    public int Id { get; set; }
    [Required, MaxLength(30)]
    public string WorkOrderNo { get; set; } = null!;
    [Required]
    public string ProductCode { get; set; } = null!;
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Planned";
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<WorkOrderMaterial> Materials { get; set; } = new List<WorkOrderMaterial>();
    public ICollection<WorkOrderRoutingStep> RoutingSteps { get; set; } = new List<WorkOrderRoutingStep>();
}
