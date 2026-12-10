using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs;

public class WorkOrderCreateDto
{
    [Required, MaxLength(30)] public string ProductCode { get; set; } = "";
    [Range(1, int.MaxValue)] public int PlannedQuantity { get; set; }
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    [MaxLength(500)] public string? Remark { get; set; }
}
public class WorkOrderQuantityDto
{
    [Required, MaxLength(30)] public string MaterialCode { get; set; } = "";
    [Range(typeof(decimal), "0.001", "999999999999999.999")]
    public decimal Quantity { get; set; }
}
public class WorkOrderCompletionDto
{
    [Range(1, int.MaxValue)] public int CompletedQuantity { get; set; }
}
public class WorkOrderMaterialDto
{
    public int Id { get; set; }
    public string MaterialCode { get; set; } = "";
    public string MaterialName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal RequiredQuantity { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal ConsumedQuantity { get; set; }
    public decimal ReturnedQuantity { get; set; }
    public decimal AvailableToConsume => IssuedQuantity - ConsumedQuantity - ReturnedQuantity;
    public decimal AvailableToReturn => IssuedQuantity - ConsumedQuantity - ReturnedQuantity;
}
public class WorkOrderResponseDto
{
    public int Id { get; set; }
    public string WorkOrderNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public string Status { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Display(Name = "工單狀態")] public string StatusName { get; set; } = "";
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public string? Remark { get; set; }
    public List<WorkOrderMaterialDto> Materials { get; set; } = [];
    public List<WorkOrderRoutingStepDto> RoutingSteps { get; set; } = [];
}
