using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs;

public class ProductionWorkReportStartDto
{
    [Required, Display(Name = "工單編號"), Description("欲進行報工的工單資料庫識別碼。")]
    public int WorkOrderId { get; set; }
    [Required, Display(Name = "工單製程站點"), Description("該工單製程站點的資料庫識別碼。")]
    public int WorkOrderRoutingStepId { get; set; }
    [Required, MaxLength(50), Display(Name = "作業人員"), Description("實際執行本次製程作業的人員。")]
    public string Operator { get; set; } = "";
    [MaxLength(30), Display(Name = "設備編號")] public string? EquipmentCode { get; set; }
    [MaxLength(500), Display(Name = "備註")] public string? Remark { get; set; }
}

public class ProductionWorkReportCompleteDto
{
    [Range(0, 1000000), Display(Name = "良品數量"), Description("本次製程完成的合格數量，可填 0。")]
    public int GoodQuantity { get; set; }
    [Range(0, 1000000), Display(Name = "不良品數量"), Description("本次製程判定的不良數量，可填 0。")]
    public int DefectQuantity { get; set; }
    [MaxLength(500), Display(Name = "備註")] public string? Remark { get; set; }
    [Display(Name = "不良原因明細")] public List<ProductionReportDefectCreateDto> Defects { get; set; } = new();
}

public class ProductionReportDefectCreateDto
{
    [Required, MaxLength(30), Display(Name = "不良代碼")] public string DefectCode { get; set; } = "";
    [Required, MaxLength(100), Display(Name = "不良原因")] public string DefectName { get; set; } = "";
    [Range(1, 1000000), Display(Name = "不良數量")] public int DefectQuantity { get; set; }
    [MaxLength(500), Display(Name = "備註")] public string? Remark { get; set; }
}

public class ProductionWorkReportCancelDto
{
    [Required, MaxLength(500), Display(Name = "取消原因")] public string Reason { get; set; } = "";
}

public class ProductionWorkReportResponseDto
{
    public int Id { get; set; }
    [Display(Name = "報工單號")] public string ReportNo { get; set; } = "";
    public int WorkOrderId { get; set; }
    [Display(Name = "工單編號")] public string WorkOrderNo { get; set; } = "";
    public int WorkOrderRoutingStepId { get; set; }
    [Display(Name = "製程序號")] public int Sequence { get; set; }
    [Display(Name = "製程代碼")] public string ProcessCode { get; set; } = "";
    [Display(Name = "製程名稱")] public string ProcessName { get; set; } = "";
    [Display(Name = "工作站代碼")] public string WorkstationCode { get; set; } = "";
    [Display(Name = "工作站名稱")] public string WorkstationName { get; set; } = "";
    [Display(Name = "設備編號")] public string? EquipmentCode { get; set; }
    [Display(Name = "設備名稱")] public string? EquipmentName { get; set; }
    [Display(Name = "作業人員")] public string Operator { get; set; } = "";
    [Display(Name = "開始時間")] public DateTime StartTime { get; set; }
    [Display(Name = "結束時間")] public DateTime? EndTime { get; set; }
    [Display(Name = "良品數量")] public int GoodQuantity { get; set; }
    [Display(Name = "不良品數量")] public int DefectQuantity { get; set; }
    [Display(Name = "總報工數量")] public int TotalQuantity => GoodQuantity + DefectQuantity;
    [Display(Name = "報工狀態")] public string Status { get; set; } = "";
    [Display(Name = "備註")] public string? Remark { get; set; }
    [Display(Name = "不良原因明細")] public List<ProductionReportDefectResponseDto> Defects { get; set; } = new();
}

public class ProductionReportDefectResponseDto
{
    public int Id { get; set; }
    [Display(Name = "不良代碼")] public string DefectCode { get; set; } = "";
    [Display(Name = "不良原因")] public string DefectName { get; set; } = "";
    [Display(Name = "不良數量")] public int DefectQuantity { get; set; }
    [Display(Name = "備註")] public string? Remark { get; set; }
}
