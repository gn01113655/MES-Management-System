using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

/// <summary>現場生產執行入口：待生產工單、派工、開工、報工、製程完工及工單完工。</summary>
[Authorize]
public class ProductionController : Controller
{
    private readonly MaterialManagementService _service;
    public ProductionController(MaterialManagementService service) => _service = service;

    [Authorize(Policy = "WorkOrders.View")]

    public async Task<IActionResult> Index(string? status = null)
    {
        ViewBag.Dispatches = new List<WorkOrderDispatchDto>();
        ViewBag.ActiveDispatchCount = 0;
        ViewBag.RunningDispatchCount = 0;
        ViewBag.PendingWorkOrderCount = 0;
        ViewBag.RunningWorkOrderCount = 0;
        try
        {
            var workOrders = await _service.GetWorkOrdersAsync();
            var dispatches = await _service.GetWorkOrderDispatchesAsync();
            ViewBag.Dispatches = dispatches;
            ViewBag.ActiveDispatchCount = dispatches.Count(x => x.Status is "已派工" or "執行中");
            ViewBag.RunningDispatchCount = dispatches.Count(x => x.Status == "執行中");
            ViewBag.PendingWorkOrderCount = workOrders.Count(x => x.Status == "Planned");
            ViewBag.RunningWorkOrderCount = workOrders.Count(x => x.Status == "InProgress");
            var activeOrders = workOrders.Where(x => x.Status is "Planned" or "InProgress");
            if (status is "Planned" or "InProgress")
                activeOrders = activeOrders.Where(x => x.Status == status);

            ViewBag.CurrentFilter = status;
            return View(activeOrders.OrderBy(x => x.PlannedStartDate).ToList());
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            ViewBag.CurrentFilter = status;
            return View(new List<WorkOrderDto>());
        }
    }

    [Authorize(Policy = "WorkOrders.View")]

    public async Task<IActionResult> Reports()
    {
        try
        {
            var reports = await _service.GetProductionReportsAsync();
            return View(reports.OrderByDescending(x => x.StartTime).ToList());
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return View(new List<ProductionReportDto>());
        }
    }

    [Authorize(Policy = "WorkOrders.View")]

    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var workOrder = await _service.GetWorkOrderAsync(id);
            if (workOrder == null) return NotFound();
            ViewBag.Dispatches = (await _service.GetWorkOrderDispatchesAsync())
                .Where(x => x.WorkOrderId == id).OrderBy(x => x.Sequence).ThenBy(x => x.Id).ToList();
            ViewBag.Reports = await _service.GetProductionReportsAsync(id);
            ViewBag.DefectReasons = await _service.GetDefectReasonsAsync();
            ViewBag.Equipments = await _service.GetEquipmentsAsync();
            return View(workOrder);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    // 不良原因主檔管理
    [HttpGet]
    [Authorize(Policy = "Quality.Abnormality.View")]
    public async Task<IActionResult> DefectReasons()
    {
        try
        {
            var reasons = await _service.GetDefectReasonsAsync(activeOnly: false);
            return View(reasons);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return View(new List<DefectReasonDto>());
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Quality.Abnormality.Manage")]
    public async Task<IActionResult> SaveDefectReason(DefectReasonDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.DefectCode) || string.IsNullOrWhiteSpace(dto.DefectName))
                throw new InvalidOperationException("不良代碼與不良原因不可空白。");

            await _service.SaveDefectReasonAsync(dto, dto.Id == 0);
            TempData["SuccessMessage"] = dto.Id == 0 ? "不良原因新增成功。" : "不良原因更新成功。";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(DefectReasons));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Quality.Abnormality.Manage")]
    public async Task<IActionResult> DeactivateDefectReason(int id)
    {
        try
        {
            await _service.DeactivateDefectReasonAsync(id);
            TempData["SuccessMessage"] = "不良原因已停用。";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(DefectReasons));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Dispatch")]
    public async Task<IActionResult> CreateDispatch(int id, WorkOrderDispatchCreateDto dto)
    {
        try
        {
            dto.WorkOrderId = id;
            var created = await _service.CreateWorkOrderDispatchAsync(dto);
            TempData["SuccessMessage"] = $"派工單 {created.DispatchNo} 建立成功。";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Start")]
    public async Task<IActionResult> DispatchAction(int id, int dispatchId, string action)
    {
        var label = action switch { "start" => "開工", "complete" => "完成製程", "cancel" => "取消派工", _ => "操作" };
        try
        {
            await _service.DispatchActionAsync(dispatchId, action);
            TempData["SuccessMessage"] = $"{label}成功。";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Dispatch")]
    public async Task<IActionResult> CancelDispatch(int id, int dispatchId, string reason)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(reason)) throw new InvalidOperationException("請填寫取消派工原因。");
            await _service.CancelWorkOrderDispatchAsync(dispatchId, reason);
            TempData["SuccessMessage"] = "派工已取消，取消原因已保留。";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Report")]
    public async Task<IActionResult> Report(int id, int stepId, string operatorName,
        int goodQuantity, int defectQuantity, string? remark,
        List<ProductionReportDefectInputDto>? defects)
    {
        try
        {
            if (goodQuantity < 0 || defectQuantity < 0 || goodQuantity + defectQuantity <= 0)
                throw new InvalidOperationException("良品與不良品數量合計必須大於 0。");
            defects = defects?.Where(x => x.DefectQuantity > 0).ToList() ?? [];
            if (defectQuantity > 0)
            {
                if (defects.Count == 0 || defects.Any(x => string.IsNullOrWhiteSpace(x.DefectCode) || string.IsNullOrWhiteSpace(x.DefectName)))
                    throw new InvalidOperationException("有不良品時，請至少填寫一筆完整的不良原因明細。");
                if (defects.Sum(x => x.DefectQuantity) != defectQuantity)
                    throw new InvalidOperationException("所有不良原因明細數量加總，必須等於不良品總數量。");
            }
            else if (defects.Count > 0)
                throw new InvalidOperationException("不良品數量為 0 時，不可填寫不良原因明細。");

            var report = await _service.StartProductionReportAsync(new ProductionReportStartDto
            {
                WorkOrderId = id, WorkOrderRoutingStepId = stepId,
                Operator = operatorName, Remark = "由 MES 現場生產看板建立報工"
            });
            ProductionReportDto result;
            try
            {
                result = await _service.CompleteProductionReportAsync(report.Id, new ProductionReportCompleteDto
                {
                    GoodQuantity = goodQuantity, DefectQuantity = defectQuantity,
                    Remark = remark, Defects = defects
                });
            }
            catch
            {
                // 完成報工失敗時關閉剛建立的作業中報工，避免卡住該製程站點。
                try { await _service.CancelProductionReportAsync(report.Id, "報工完成失敗，系統自動取消，請重新報工。"); }
                catch { /* 保留原始報工錯誤；取消失敗時由 API 錯誤紀錄追查。 */ }
                throw;
            }
            TempData["SuccessMessage"] = $"報工單 {result.ReportNo} 完成：良品 {result.GoodQuantity} 件、不良品 {result.DefectQuantity} 件。";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Complete")]
    public async Task<IActionResult> CompleteWorkOrder(int id, WorkOrderCompletionDto dto)
    {
        try
        {
            await _service.WorkOrderActionAsync(id, "complete", dto);
            TempData["SuccessMessage"] = "工單完工登記成功。";
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }
}
