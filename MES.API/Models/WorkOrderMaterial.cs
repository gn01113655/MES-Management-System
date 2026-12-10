using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class WorkOrderMaterial
{
    [Key]
    public int Id { get; set; }
    public int WorkOrderId { get; set; }
    [Required, MaxLength(30)]
    public string MaterialCode { get; set; } = null!;
    public decimal RequiredQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal ConsumedQuantity { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
    public WorkOrder WorkOrder { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
