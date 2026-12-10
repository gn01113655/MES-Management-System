using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs;

public class WorkstationDto
{
    [Required, StringLength(30)] public string WorkstationCode { get; set; } = "";
    [Required, StringLength(100)] public string WorkstationName { get; set; } = "";
    [StringLength(100)] public string? Location { get; set; }
    [Required] public string Status { get; set; } = "Active";
}
public class ProcessDto
{
    [Required, StringLength(30)] public string ProcessCode { get; set; } = "";
    [Required, StringLength(100)] public string ProcessName { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
    [Range(typeof(decimal), "0", "999999999999999.999")] public decimal StandardTimeMinutes { get; set; }
    [Required] public string Status { get; set; } = "Active";
}
public class ProductRoutingStepInputDto
{
    [Range(1, int.MaxValue)] public int Sequence { get; set; }
    [Required, StringLength(30)] public string ProcessCode { get; set; } = "";
    [Required, StringLength(30)] public string WorkstationCode { get; set; } = "";
    [Range(typeof(decimal), "0", "999999999999999.999")] public decimal? StandardTimeMinutes { get; set; }
}
public class ProductRoutingSaveDto
{
    [Required, StringLength(30)] public string ProductCode { get; set; } = "";
    [Required, StringLength(100)] public string RoutingName { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<ProductRoutingStepInputDto> Steps { get; set; } = [];
}
public class ProductRoutingStepDto
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public string ProcessCode { get; set; } = "";
    public string ProcessName { get; set; } = "";
    public string WorkstationCode { get; set; } = "";
    public string WorkstationName { get; set; } = "";
    public decimal StandardTimeMinutes { get; set; }
}
public class ProductRoutingDto
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string RoutingName { get; set; } = "";
    public int Version { get; set; }
    public bool IsActive { get; set; }
    public List<ProductRoutingStepDto> Steps { get; set; } = [];
}
public class WorkOrderRoutingStepDto
{
    public int Id { get; set; }
    public int Sequence { get; set; }
    public string ProcessCode { get; set; } = "";
    public string ProcessName { get; set; } = "";
    public string WorkstationCode { get; set; } = "";
    public string WorkstationName { get; set; } = "";
    public decimal StandardTimeMinutes { get; set; }
    public string Status { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "製程狀態")] public string StatusName { get; set; } = "";
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public string? Remark { get; set; }
}
