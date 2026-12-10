using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class ProductRouting
{
    [Key]
    public int Id { get; set; }
    [Required, MaxLength(30)]
    public string ProductCode { get; set; } = "";
    [Required, MaxLength(100)]
    public string RoutingName { get; set; } = "";
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Product Product { get; set; } = null!;
    public ICollection<ProductRoutingStep> Steps { get; set; } = new List<ProductRoutingStep>();
}
