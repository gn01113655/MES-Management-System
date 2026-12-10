using Microsoft.AspNetCore.Mvc;
using MES.Web.Services;
using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;
[Authorize]
public class WorkOrderAnalysisController : Controller
{
    private readonly WorkOrderAnalysisService _service;
    public WorkOrderAnalysisController(WorkOrderAnalysisService service) => _service = service;
    [Authorize(Policy = "Reports.WorkOrder.View")]
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
    {
        var start = (startDate ?? DateTime.Today.AddDays(-30)).Date;
        var end = (endDate ?? DateTime.Today).Date;
        if (start > end) { ModelState.AddModelError("", "開始日期不可晚於結束日期。"); return View(null); }
        try {
            ViewBag.StartDate = start.ToString("yyyy-MM-dd");
            ViewBag.EndDate = end.ToString("yyyy-MM-dd");
            return View(await _service.GetAsync(start,end));
        } catch (Exception ex) {
            ViewBag.Error = "報表資料載入失敗：" + ex.Message;
            ViewBag.StartDate = start.ToString("yyyy-MM-dd");
            ViewBag.EndDate = end.ToString("yyyy-MM-dd");
            return View(null);
        }
    }
}
