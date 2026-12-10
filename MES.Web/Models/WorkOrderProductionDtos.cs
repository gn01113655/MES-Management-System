using System.ComponentModel.DataAnnotations;

namespace MES.Web.Models;

public class WorkOrderUpdateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "預計數量必須大於 0")]
    public int PlannedQuantity { get; set; }
    public DateTime PlannedStartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    [StringLength(500, ErrorMessage = "備註不可超過 500 個字")]
    public string? Remark { get; set; }
}

public class WorkOrderDispatchCreateDto
{
    public int WorkOrderId { get; set; }
    public int WorkOrderRoutingStepId { get; set; }
    [Required, StringLength(30)]
    public string WorkstationCode { get; set; } = "";
    [Required, StringLength(30)] public string EquipmentCode { get; set; } = "";
    [Required, StringLength(50, ErrorMessage = "操作人員不可超過 50 個字")]
    public string Operator { get; set; } = "";
    public DateTime PlannedStartTime { get; set; } = DateTime.Today.AddHours(8);
    public DateTime PlannedEndTime { get; set; } = DateTime.Today.AddHours(17);
    [StringLength(500)] public string? Remark { get; set; }
}

public class WorkOrderDispatchDto
{
    public int Id { get; set; }
    public string DispatchNo { get; set; } = "";
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = "";
    public int WorkOrderRoutingStepId { get; set; }
    public int Sequence { get; set; }
    public string ProcessName { get; set; } = "";
    public string WorkstationCode { get; set; } = "";
    public string WorkstationName { get; set; } = "";
    public string? EquipmentCode { get; set; }
    public string? EquipmentName { get; set; }
    public string Operator { get; set; } = "";
    public DateTime PlannedStartTime { get; set; }
    public DateTime PlannedEndTime { get; set; }
    public string Status { get; set; } = "";
    public DateTime? DispatchedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? Remark { get; set; }
}

public class ProductionReportStartDto
{
    public int WorkOrderId { get; set; }
    public int WorkOrderRoutingStepId { get; set; }
    [Required, StringLength(50)] public string Operator { get; set; } = "";
    [StringLength(500)] public string? Remark { get; set; }
}

public class ProductionReportDefectInputDto
{
    [Required, StringLength(30)] public string DefectCode { get; set; } = "";
    [Required, StringLength(100)] public string DefectName { get; set; } = "";
    [Range(0, int.MaxValue, ErrorMessage = "不良數量不可小於 0")] public int DefectQuantity { get; set; }
    [StringLength(500)] public string? Remark { get; set; }
}

public class ProductionReportCompleteDto
{
    [Range(0, int.MaxValue, ErrorMessage = "良品數量不可小於 0")] public int GoodQuantity { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "不良品數量不可小於 0")] public int DefectQuantity { get; set; }
    [StringLength(500)] public string? Remark { get; set; }
    public List<ProductionReportDefectInputDto> Defects { get; set; } = [];
}

public class ProductionReportDto
{
    public int Id { get; set; }
    public string ReportNo { get; set; } = "";
    public int WorkOrderId { get; set; }
    public string WorkOrderNo { get; set; } = "";
    public int WorkOrderRoutingStepId { get; set; }
    public int Sequence { get; set; }
    public string ProcessCode { get; set; } = "";
    public string ProcessName { get; set; } = "";
    public string WorkstationCode { get; set; } = "";
    public string WorkstationName { get; set; } = "";
    public string? EquipmentCode { get; set; }
    public string? EquipmentName { get; set; }
    public string Operator { get; set; } = "";
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int GoodQuantity { get; set; }
    public int DefectQuantity { get; set; }
    public int TotalQuantity { get; set; }
    public string Status { get; set; } = "";
    public string? Remark { get; set; }
}
