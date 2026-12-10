using System.ComponentModel.DataAnnotations;

namespace MES.Web.Models;

public class WorkOrderCreateDto
{
    [Required(ErrorMessage="請選擇產品"), StringLength(30)]
    public string ProductCode { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage="預計數量必須大於 0")]
    public int PlannedQuantity { get; set; } = 1;
    public DateTime PlannedStartDate { get; set; } = DateTime.Today;
    public DateTime PlannedEndDate { get; set; } = DateTime.Today.AddDays(7);
    [StringLength(500)] public string? Remark { get; set; }
}
public class WorkOrderQuantityDto
{
    [Required] public string MaterialCode { get; set; } = "";
    [Range(typeof(decimal),"0.001","999999999999999.999",ErrorMessage="數量必須大於 0")]
    public decimal Quantity { get; set; }
}
public class WorkOrderCompletionDto
{
    [Range(1,int.MaxValue,ErrorMessage="完工數量必須大於 0")]
    public int CompletedQuantity { get; set; }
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
    public decimal AvailableToConsume { get; set; }
    public decimal AvailableToReturn { get; set; }
}
public class WorkOrderDto
{
    public int Id { get; set; }
    public string WorkOrderNo { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public int PlannedQuantity { get; set; }
    public int CompletedQuantity { get; set; }
    public string Status { get; set; } = "";
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public string? Remark { get; set; }
    public List<WorkOrderMaterialDto> Materials { get; set; } = [];
    public List<WorkOrderRoutingStepDto> RoutingSteps { get; set; } = [];
}
