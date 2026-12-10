using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class ProductRoutingStep
{
    [Key]
    public int Id { get; set; }
    public int ProductRoutingId { get; set; }
    public int Sequence { get; set; }
    [Required, MaxLength(30)]
    public string ProcessCode { get; set; } = "";
    [Required, MaxLength(30)]
    public string WorkstationCode { get; set; } = "";
    public decimal StandardTimeMinutes { get; set; }
    public ProductRouting ProductRouting { get; set; } = null!;
    public Process Process { get; set; } = null!;
    public Workstation Workstation { get; set; } = null!;
}
