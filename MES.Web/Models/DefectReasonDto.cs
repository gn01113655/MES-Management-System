namespace MES.Web.Models;

public class DefectReasonDto
{
    public int Id { get; set; }
    public string DefectCode { get; set; } = "";
    public string DefectName { get; set; } = "";
    public string? Category { get; set; }
    public bool IsActive { get; set; } = true;
}
