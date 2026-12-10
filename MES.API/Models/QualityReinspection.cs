using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class QualityReinspection
{
    [Key] public int Id { get; set; }
    public int QualityAbnormalityId { get; set; }
    [Required, MaxLength(10)] public string InspectionResult { get; set; } = "";
    public decimal? MeasuredValue { get; set; }
    [Required, MaxLength(50)] public string Inspector { get; set; } = "";
    public DateTime InspectedAt { get; set; } = DateTime.Now;
    [MaxLength(500)] public string? Remark { get; set; }
    public QualityAbnormality QualityAbnormality { get; set; } = null!;
}
