namespace MES.Web.Models;

public class QualityAnalysisDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int InspectionCount { get; set; }
    public int PassCount { get; set; }
    public int FailCount { get; set; }
    public decimal PassRate { get; set; }
    public int AbnormalityCount { get; set; }
    public int OpenAbnormalityCount { get; set; }
    public int ClosedAbnormalityCount { get; set; }
    public int ReinspectionCount { get; set; }
    public int ReinspectionPassCount { get; set; }
    public List<QualityGroupDto> ProductAnalysis { get; set; } = new();
    public List<QualityGroupDto> ProcessAnalysis { get; set; } = new();
    public List<DailyInspectionDto> DailyTrend { get; set; } = new();
    public List<DefectParetoDto> DefectPareto { get; set; } = new();
    public List<QualityAbnormalityRowDto> Abnormalities { get; set; } = new();
}
public class QualityGroupDto
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int InspectionCount { get; set; }
    public int PassCount { get; set; }
    public int FailCount { get; set; }
    public decimal PassRate { get; set; }
}
public class DailyInspectionDto
{
    public DateTime Date { get; set; }
    public int PassCount { get; set; }
    public int FailCount { get; set; }
}
public class DefectParetoDto
{
    public string DefectCode { get; set; } = "";
    public string DefectName { get; set; } = "";
    public int Quantity { get; set; }
}
public class QualityAbnormalityRowDto
{
    public string AbnormalityNo { get; set; } = "";
    public string WorkOrderNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProcessName { get; set; } = "";
    public string InspectionItemName { get; set; } = "";
    public string Severity { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime ReportedAt { get; set; }
    public int ReinspectionCount { get; set; }
    public string? LatestReinspectionResult { get; set; }
}
public class QualityAnalysisViewModel
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public QualityAnalysisDto Summary { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
