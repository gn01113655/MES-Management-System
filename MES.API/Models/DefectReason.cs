using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

/// <summary>生產報工可選用的不良原因主檔。</summary>
public class DefectReason
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string DefectCode { get; set; } = "";

    [Required, MaxLength(100)]
    public string DefectName { get; set; } = "";

    [MaxLength(100)]
    public string? Category { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }
}
