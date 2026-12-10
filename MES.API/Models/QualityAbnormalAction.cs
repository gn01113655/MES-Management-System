using System.ComponentModel.DataAnnotations;
namespace MES.API.Models;
public class QualityAbnormalAction
{
    [Key] public int Id { get; set; }
    public int QualityAbnormalityId { get; set; }
    [Required, MaxLength(30)] public string ActionType { get; set; } = "Correction";
    [Required, MaxLength(1000)] public string Description { get; set; } = "";
    [Required, MaxLength(50)] public string ResponsiblePerson { get; set; } = "";
    public DateTime ActionDate { get; set; } = DateTime.Now;
    public QualityAbnormality QualityAbnormality { get; set; } = null!;
}
