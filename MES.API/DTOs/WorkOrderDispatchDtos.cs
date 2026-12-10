using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs;

public class WorkOrderUpdateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "預計生產數量必須大於 0。")]
    [Display(Name = "預計生產數量")]
    public int PlannedQuantity { get; set; }
    [Display(Name = "預計開工日期")] public DateTime PlannedStartDate { get; set; }
    [Display(Name = "預計完工日期")] public DateTime PlannedEndDate { get; set; }
    [MaxLength(500, ErrorMessage = "備註不可超過 500 個字元。")]
    [Display(Name = "備註")] public string? Remark { get; set; }
}

public class WorkOrderDispatchCreateDto
{
    [Range(1, int.MaxValue, ErrorMessage = "工單識別碼必須大於 0。")]
    [Display(Name = "工單識別碼")] public int WorkOrderId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "工單製程站點識別碼必須大於 0。")]
    [Display(Name = "工單製程站點")] public int WorkOrderRoutingStepId { get; set; }
    [Required, MaxLength(30, ErrorMessage = "工作站代碼不可超過 30 個字元。")]
    [Display(Name = "工作站代碼")] public string WorkstationCode { get; set; } = "";
    [Required, MaxLength(30, ErrorMessage = "設備編號不可超過 30 個字元。")]
    [Display(Name = "設備編號")] public string EquipmentCode { get; set; } = "";
    [Required, MaxLength(50, ErrorMessage = "作業人員不可超過 50 個字元。")]
    [Display(Name = "作業人員")] public string Operator { get; set; } = "";
    [Display(Name = "預計開始時間")] public DateTime PlannedStartTime { get; set; }
    [Display(Name = "預計結束時間")] public DateTime PlannedEndTime { get; set; }
    [MaxLength(500), Display(Name = "備註")] public string? Remark { get; set; }
}

public class WorkOrderDispatchResponseDto
{
    [Display(Name = "派工識別碼")] public int Id { get; set; }
    [Display(Name = "派工單號")] public string DispatchNo { get; set; } = "";
    [Display(Name = "工單識別碼")] public int WorkOrderId { get; set; }
    [Display(Name = "工單編號")] public string WorkOrderNo { get; set; } = "";
    [Display(Name = "工單製程站點識別碼")] public int WorkOrderRoutingStepId { get; set; }
    [Display(Name = "工作站代碼")] public string WorkstationCode { get; set; } = "";
    [Display(Name = "製程序號")] public int Sequence { get; set; }
    [Display(Name = "製程名稱")] public string ProcessName { get; set; } = "";
    [Display(Name = "工作站名稱")] public string WorkstationName { get; set; } = "";
    [Display(Name = "設備編號")] public string? EquipmentCode { get; set; }
    [Display(Name = "設備名稱")] public string? EquipmentName { get; set; }
    [Display(Name = "作業人員")] public string Operator { get; set; } = "";
    [Display(Name = "預計開始時間")] public DateTime PlannedStartTime { get; set; }
    [Display(Name = "預計結束時間")] public DateTime PlannedEndTime { get; set; }
    [Display(Name = "派工狀態")] public string Status { get; set; } = "";
    [Display(Name = "派工時間")] public DateTime DispatchedAt { get; set; }
    [Display(Name = "實際開始時間")] public DateTime? StartedAt { get; set; }
    [Display(Name = "完成時間")] public DateTime? CompletedAt { get; set; }
    [Display(Name = "取消時間")] public DateTime? CancelledAt { get; set; }
    [Display(Name = "備註")] public string? Remark { get; set; }
}

public class WorkOrderDispatchCancelDto
{
    [Required, MaxLength(500), Display(Name = "取消原因")]
    public string Reason { get; set; } = "";
}
