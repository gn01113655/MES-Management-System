using System.ComponentModel.DataAnnotations;
namespace MES.API.DTOs;

public class QualityAbnormalityStatusDto
{
    [Required, MaxLength(30)] public string Status { get; set; } = "";
}

public class QualityAbnormalActionCreateDto
{
    [Required, MaxLength(30)] public string ActionType { get; set; } = "Correction";
    [Required, MaxLength(1000)] public string Description { get; set; } = "";
    [Required, MaxLength(50)] public string ResponsiblePerson { get; set; } = "";
}

public class QualityReinspectionCreateDto
{
    [Required, MaxLength(10)] public string InspectionResult { get; set; } = "";
    public decimal? MeasuredValue { get; set; }
    [Required, MaxLength(50)] public string Inspector { get; set; } = "";
    [MaxLength(500)] public string? Remark { get; set; }
}
