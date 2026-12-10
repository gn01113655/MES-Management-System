using Microsoft.AspNetCore.Authorization;
using MES.API.Data; using MES.API.DTOs; using MES.API.Models; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using System.Data;
namespace MES.API.Controllers;
[ApiController, Route("api/quality")]
public class QualityController : ControllerBase {
 private readonly MESDbContext _db; public QualityController(MESDbContext db)=>_db=db;
 [Authorize(Policy = "Quality.Inspect")]
 [HttpGet("items")] public async Task<IActionResult> GetItems()=>Ok(await _db.InspectionItems.OrderBy(x=>x.ItemCode).ToListAsync());
 [Authorize(Policy = "Quality.Specification.Manage")]
 [HttpPost("items")] public async Task<IActionResult> CreateItem(InspectionItemSaveDto d){ if(d.InspectionType!="Numeric"&&d.InspectionType!="Visual")return BadRequest(new{message="檢驗類型只能是 Numeric 或 Visual。"}); if(await _db.InspectionItems.AnyAsync(x=>x.ItemCode==d.ItemCode))return Conflict(new{message="檢驗項目代碼已存在。"}); var x=new InspectionItem{ItemCode=d.ItemCode.Trim(),ItemName=d.ItemName.Trim(),InspectionType=d.InspectionType,Unit=d.Unit,Description=d.Description,IsActive=d.IsActive};_db.InspectionItems.Add(x);await _db.SaveChangesAsync();return Ok(x); }
 [Authorize(Policy = "Quality.Specification.Manage")]
 [HttpPut("items/{id:int}")] public async Task<IActionResult> UpdateItem(int id,InspectionItemSaveDto d){var x=await _db.InspectionItems.FindAsync(id);if(x==null)return NotFound();if(d.InspectionType!="Numeric"&&d.InspectionType!="Visual")return BadRequest(new{message="檢驗類型只能是 Numeric 或 Visual。"});x.ItemName=d.ItemName.Trim();x.InspectionType=d.InspectionType;x.Unit=d.Unit;x.Description=d.Description;x.IsActive=d.IsActive;await _db.SaveChangesAsync();return Ok(x);}
 [Authorize(Policy = "Quality.Inspect")]
 [HttpGet("specifications")] public async Task<IActionResult> GetSpecs([FromQuery]string? productCode)=>Ok(await _db.InspectionSpecifications.Include(x=>x.InspectionItem).Include(x=>x.Process).Where(x=>productCode==null||x.ProductCode==productCode).OrderBy(x=>x.ProductCode).ToListAsync());
 [Authorize(Policy = "Quality.Specification.Manage")]
 [HttpPost("specifications")] public async Task<IActionResult> CreateSpec(InspectionSpecificationSaveDto d){if(d.SampleSize<1)return BadRequest(new{message="抽樣數量必須大於 0。"});if(d.LowerLimit.HasValue&&d.UpperLimit.HasValue&&d.LowerLimit.Value>d.UpperLimit.Value)return BadRequest(new{message="下限不可大於上限。"});if(!await _db.Products.AnyAsync(x=>x.ProductCode==d.ProductCode)||!await _db.Processes.AnyAsync(x=>x.ProcessCode==d.ProcessCode)||!await _db.InspectionItems.AnyAsync(x=>x.Id==d.InspectionItemId&&x.IsActive))return BadRequest(new{message="產品、製程或啟用中的檢驗項目不存在。"});if(await _db.InspectionSpecifications.AnyAsync(x=>x.ProductCode==d.ProductCode&&x.ProcessCode==d.ProcessCode&&x.InspectionItemId==d.InspectionItemId))return Conflict(new{message="相同產品、製程及檢驗項目已設定規格。"});var x=new InspectionSpecification{ProductCode=d.ProductCode,ProcessCode=d.ProcessCode,InspectionItemId=d.InspectionItemId,TargetValue=d.TargetValue,LowerLimit=d.LowerLimit,UpperLimit=d.UpperLimit,SampleSize=d.SampleSize,InspectionFrequency=d.InspectionFrequency,IsActive=d.IsActive};_db.InspectionSpecifications.Add(x);await _db.SaveChangesAsync();return Ok(x);}
 [Authorize(Policy = "Quality.Specification.Manage")]
 [HttpPut("specifications/{id:int}")] public async Task<IActionResult> UpdateSpec(int id,InspectionSpecificationSaveDto d){var x=await _db.InspectionSpecifications.FindAsync(id);if(x==null)return NotFound();if(d.SampleSize<1||(d.LowerLimit.HasValue&&d.UpperLimit.HasValue&&d.LowerLimit.Value>d.UpperLimit.Value))return BadRequest(new{message="抽樣數量或規格上下限不正確。"});x.TargetValue=d.TargetValue;x.LowerLimit=d.LowerLimit;x.UpperLimit=d.UpperLimit;x.SampleSize=d.SampleSize;x.InspectionFrequency=d.InspectionFrequency;x.IsActive=d.IsActive;await _db.SaveChangesAsync();return Ok(x);}
 [Authorize(Policy = "Quality.Inspect")]
 [HttpGet("records")] public async Task<IActionResult> GetRecords([FromQuery]int? workOrderId)=>Ok(await _db.InspectionRecords.Include(x=>x.InspectionItem).Include(x=>x.WorkOrder).Include(x=>x.WorkOrderRoutingStep).Where(x=>workOrderId==null||x.WorkOrderId==workOrderId).OrderByDescending(x=>x.InspectedAt).Select(x=>new {x.Id,x.WorkOrderId,WorkOrderNo=x.WorkOrder.WorkOrderNo,x.WorkOrderRoutingStepId,ProcessName=x.WorkOrderRoutingStep.ProcessName,x.InspectionItem.ItemCode,x.InspectionItem.ItemName,x.MeasuredValue,x.InspectionResult,x.Inspector,x.InspectedAt,x.Remark,x.TargetValueSnapshot,x.LowerLimitSnapshot,x.UpperLimitSnapshot,x.UnitSnapshot}).ToListAsync());
 [Authorize(Policy = "Quality.Inspect")]
 [HttpPost("records")] public async Task<IActionResult> CreateRecord(InspectionRecordCreateDto d){var step=await _db.WorkOrderRoutingSteps.Include(x=>x.WorkOrder).FirstOrDefaultAsync(x=>x.Id==d.WorkOrderRoutingStepId&&x.WorkOrderId==d.WorkOrderId);if(step==null)return BadRequest(new{message="指定製程站不屬於此工單。"});var spec=await _db.InspectionSpecifications.Include(x=>x.InspectionItem).FirstOrDefaultAsync(x=>x.Id==d.InspectionSpecificationId&&x.IsActive);if(spec==null)return NotFound(new{message="找不到啟用中的檢驗規格。"});if(spec.ProductCode!=step.WorkOrder.ProductCode||spec.ProcessCode!=step.ProcessCode)return BadRequest(new{message="檢驗規格與工單產品或製程不符。"});string result;if(spec.InspectionItem.InspectionType=="Numeric"){if(!d.MeasuredValue.HasValue)return BadRequest(new{message="數值檢驗必須輸入測量值。"});result=(!spec.LowerLimit.HasValue||d.MeasuredValue.Value>=spec.LowerLimit.Value)&&(!spec.UpperLimit.HasValue||d.MeasuredValue.Value<=spec.UpperLimit.Value)?"Pass":"Fail";}else{if(d.ManualResult!="Pass"&&d.ManualResult!="Fail")return BadRequest(new{message="外觀檢驗必須人工選擇 Pass 或 Fail。"});result=d.ManualResult;}
 var row=new InspectionRecord{WorkOrderId=d.WorkOrderId,WorkOrderRoutingStepId=d.WorkOrderRoutingStepId,InspectionSpecificationId=spec.Id,InspectionItemId=spec.InspectionItemId,MeasuredValue=d.MeasuredValue,InspectionResult=result,Inspector=d.Inspector.Trim(),Remark=d.Remark,TargetValueSnapshot=spec.TargetValue,LowerLimitSnapshot=spec.LowerLimit,UpperLimitSnapshot=spec.UpperLimit,UnitSnapshot=spec.InspectionItem.Unit,InspectedAt=DateTime.Now,CreatedAt=DateTime.Now};if(string.IsNullOrWhiteSpace(row.Inspector))return BadRequest(new{message="請輸入檢驗人員。"});await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
 _db.InspectionRecords.Add(row);
 await _db.SaveChangesAsync();
 QualityAbnormality? abnormality = null;
 if (result == "Fail")
 {
     var day = DateTime.Now.ToString("yyyyMMdd");
     var prefix = $"QN{day}-";
     var lastNo = await _db.QualityAbnormalities
         .Where(x => x.AbnormalityNo.StartsWith(prefix))
         .OrderByDescending(x => x.AbnormalityNo)
         .Select(x => x.AbnormalityNo)
         .FirstOrDefaultAsync();
     var sequence = 1;
     if (lastNo != null && int.TryParse(lastNo.Substring(prefix.Length), out var lastSequence))
         sequence = lastSequence + 1;
     abnormality = new QualityAbnormality
     {
         AbnormalityNo = $"{prefix}{sequence:0000}",
         InspectionRecordId = row.Id,
         WorkOrderId = row.WorkOrderId,
         WorkOrderRoutingStepId = row.WorkOrderRoutingStepId,
         InspectionItemId = row.InspectionItemId,
         AbnormalityDescription = string.IsNullOrWhiteSpace(row.Remark)
             ? $"IPQC 檢驗不合格：{spec.InspectionItem.ItemName}"
             : row.Remark.Trim(),
         Severity = "Minor",
         Status = "Open",
         ReportedBy = row.Inspector,
         ReportedAt = row.InspectedAt
     };
     _db.QualityAbnormalities.Add(abnormality);
     await _db.SaveChangesAsync();
 }
 await tx.CommitAsync();
 return Ok(new { row.Id,row.WorkOrderId,row.WorkOrderRoutingStepId,row.InspectionSpecificationId,row.InspectionItemId,row.MeasuredValue,row.InspectionResult,row.Inspector,row.InspectedAt,row.TargetValueSnapshot,row.LowerLimitSnapshot,row.UpperLimitSnapshot,row.UnitSnapshot, abnormalityId = abnormality?.Id, abnormalityNo = abnormality?.AbnormalityNo });}

 [Authorize(Policy = "Quality.Abnormality.View")]
 [HttpGet("abnormalities")]
 public async Task<IActionResult> GetAbnormalities([FromQuery] string? status, [FromQuery] string? workOrderNo)
 {
     var query = _db.QualityAbnormalities
         .Include(x => x.WorkOrder).Include(x => x.WorkOrderRoutingStep).Include(x => x.InspectionItem)
         .AsQueryable();
     if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.Status == status);
     if (!string.IsNullOrWhiteSpace(workOrderNo)) query = query.Where(x => x.WorkOrder.WorkOrderNo.Contains(workOrderNo));
     var rows = await query.OrderByDescending(x => x.ReportedAt).Select(x => new {
         x.Id, x.AbnormalityNo, x.InspectionRecordId, WorkOrderNo = x.WorkOrder.WorkOrderNo,
         x.WorkOrderId, x.WorkOrderRoutingStepId, ProcessName = x.WorkOrderRoutingStep.ProcessName,
         x.InspectionItemId, InspectionItemName = x.InspectionItem.ItemName,
         x.AbnormalityDescription, x.Severity, x.Status, x.ReportedBy, x.ReportedAt, x.ClosedAt
     }).ToListAsync();
     return Ok(rows);
 }

 [Authorize(Policy = "Quality.Abnormality.View")]
 [HttpGet("abnormalities/{id:int}")]
 public async Task<IActionResult> GetAbnormality(int id)
 {
     var x = await _db.QualityAbnormalities
         .Include(a => a.WorkOrder).Include(a => a.WorkOrderRoutingStep).Include(a => a.InspectionItem)
         .Include(a => a.InspectionRecord).Include(a => a.Actions).Include(a => a.Reinspections)
         .FirstOrDefaultAsync(a => a.Id == id);
     if (x == null) return NotFound();
     return Ok(new {
         x.Id, x.AbnormalityNo, x.InspectionRecordId, WorkOrderNo = x.WorkOrder.WorkOrderNo,
         x.WorkOrderId, x.WorkOrderRoutingStepId, ProcessName = x.WorkOrderRoutingStep.ProcessName,
         InspectionItemName = x.InspectionItem.ItemName, x.AbnormalityDescription, x.Severity,
         x.Status, x.ReportedBy, x.ReportedAt, x.ClosedAt,
         InspectionResult = x.InspectionRecord.InspectionResult,
         Actions = x.Actions.OrderBy(a => a.ActionDate).Select(a => new { a.Id, a.ActionType, a.Description, a.ResponsiblePerson, a.ActionDate }),
         Reinspections = x.Reinspections.OrderBy(r => r.InspectedAt).Select(r => new { r.Id, r.InspectionResult, r.MeasuredValue, r.Inspector, r.InspectedAt, r.Remark })
     });
 }

 [Authorize(Policy = "Quality.Abnormality.Manage")]
 [HttpPut("abnormalities/{id:int}/status")]
 public async Task<IActionResult> UpdateAbnormalityStatus(int id, QualityAbnormalityStatusDto d)
 {
     var x = await _db.QualityAbnormalities.Include(a => a.Reinspections).FirstOrDefaultAsync(a => a.Id == id);
     if (x == null) return NotFound();
     var allowed = new[] { "Open", "Processing", "PendingReinspection", "Resolved", "Closed" };
     if (!allowed.Contains(d.Status)) return BadRequest(new { message = "不支援的異常狀態。" });

     if (d.Status == "Resolved" && (x.Reinspections.OrderByDescending(r => r.InspectedAt).FirstOrDefault()?.InspectionResult != "Pass"))
         return Conflict(new { message = "最近一次複驗尚未 Pass，不能標記為已改善。" });
     if (d.Status == "Closed" && (x.Reinspections.OrderByDescending(r => r.InspectedAt).FirstOrDefault()?.InspectionResult != "Pass"))
         return Conflict(new { message = "最近一次複驗尚未 Pass，不能結案。" });
     x.Status = d.Status;
     x.ClosedAt = d.Status == "Closed" ? DateTime.Now : null;
     await _db.SaveChangesAsync();
     return Ok(new { x.Id, x.AbnormalityNo, x.Status, x.ClosedAt });
 }

 [Authorize(Policy = "Quality.Abnormality.Manage")]
 [HttpPost("abnormalities/{id:int}/actions")]
    public async Task<IActionResult> CreateAbnormalityAction(
    int id,
    QualityAbnormalActionCreateDto d)
    {
        var abnormality = await _db.QualityAbnormalities.FindAsync(id);

        if (abnormality == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(d.Description) ||
            string.IsNullOrWhiteSpace(d.ResponsiblePerson))
        {
            return BadRequest(new
            {
                message = "處置內容及負責人不可空白。"
            });
        }

        if (abnormality.Status == "Closed")
            return Conflict(new
            {
                message = "已結案異常單不可新增處置。"
            });

        var action = new QualityAbnormalAction
        {
            QualityAbnormalityId = id,
            ActionType = d.ActionType,
            Description = d.Description.Trim(),
            ResponsiblePerson = d.ResponsiblePerson.Trim(),
            ActionDate = DateTime.Now
        };

        _db.QualityAbnormalActions.Add(action);

        abnormality.Status = "Processing";

        await _db.SaveChangesAsync();

        // 使用匿名物件回傳，避免 Entity 循環參照
        return Ok(new
        {
            id = action.Id,
            qualityAbnormalityId = action.QualityAbnormalityId,
            actionType = action.ActionType,
            description = action.Description,
            responsiblePerson = action.ResponsiblePerson,
            actionDate = action.ActionDate
        });
    }

    [Authorize(Policy = "Quality.Abnormality.Manage")]
    [HttpPost("abnormalities/{id:int}/reinspections")]
 public async Task<IActionResult> CreateReinspection(int id, QualityReinspectionCreateDto d)
 {
     var abnormality = await _db.QualityAbnormalities.FindAsync(id);
     if (abnormality == null) return NotFound();
     if (abnormality.Status == "Closed") return Conflict(new { message = "已結案異常單不可複驗。" });
     if (d.InspectionResult != "Pass" && d.InspectionResult != "Fail")
         return BadRequest(new { message = "複驗結果只能是 Pass 或 Fail。" });
     if (string.IsNullOrWhiteSpace(d.Inspector)) return BadRequest(new { message = "請輸入複驗人員。" });
     var row = new QualityReinspection { QualityAbnormalityId = id, InspectionResult = d.InspectionResult, MeasuredValue = d.MeasuredValue, Inspector = d.Inspector.Trim(), InspectedAt = DateTime.Now, Remark = d.Remark };
     _db.QualityReinspections.Add(row);
     abnormality.Status = d.InspectionResult == "Pass" ? "Resolved" : "Processing";
     await _db.SaveChangesAsync();
        return Ok(new
        {
            id = row.Id,
            qualityAbnormalityId = row.QualityAbnormalityId,
            inspectionResult = row.InspectionResult,
            measuredValue = row.MeasuredValue,
            inspector = row.Inspector,
            inspectedAt = row.InspectedAt,
            remark = row.Remark
        });
 }

 [Authorize(Policy = "Quality.Abnormality.View")]
 [HttpGet("abnormalities/{id:int}/actions")]
 public async Task<IActionResult> GetAbnormalityActions(int id)
 {
     if (!await _db.QualityAbnormalities.AnyAsync(x => x.Id == id)) return NotFound();
     return Ok(await _db.QualityAbnormalActions.Where(x => x.QualityAbnormalityId == id).OrderBy(x => x.ActionDate).Select(x => new { x.Id, x.QualityAbnormalityId, x.ActionType, x.Description, x.ResponsiblePerson, x.ActionDate }).ToListAsync());
 }

 [Authorize(Policy = "Quality.Abnormality.View")]
 [HttpGet("abnormalities/{id:int}/reinspections")]
 public async Task<IActionResult> GetReinspections(int id)
 {
     if (!await _db.QualityAbnormalities.AnyAsync(x => x.Id == id)) return NotFound();
     return Ok(await _db.QualityReinspections.Where(x => x.QualityAbnormalityId == id).OrderBy(x => x.InspectedAt).Select(x => new { x.Id, x.QualityAbnormalityId, x.InspectionResult, x.MeasuredValue, x.Inspector, x.InspectedAt, x.Remark }).ToListAsync());
 }
}
