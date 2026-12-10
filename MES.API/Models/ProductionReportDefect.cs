using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

/// <summary>單筆報工的不良原因明細。</summary>
public class ProductionReportDefect
{
    [Key] public int Id { get; set; }
    public int ProductionWorkReportId { get; set; }
    [Required, MaxLength(30)] public string DefectCode { get; set; } = "";
    [Required, MaxLength(100)] public string DefectName { get; set; } = "";
    public int DefectQuantity { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
    public ProductionWorkReport ProductionWorkReport { get; set; } = null!;
}
