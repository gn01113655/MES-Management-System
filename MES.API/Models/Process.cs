using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class Process
{
    [Key, MaxLength(30)]
    public string ProcessCode { get; set; } = "";
    [Required, MaxLength(100)]
    public string ProcessName { get; set; } = "";
    [MaxLength(500)]
    public string? Description { get; set; }
    public decimal StandardTimeMinutes { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
