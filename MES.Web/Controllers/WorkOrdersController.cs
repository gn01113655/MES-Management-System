using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class WorkOrdersController : Controller
{
    private readonly MaterialManagementService _service;
    public WorkOrdersController(MaterialManagementService service) => _service = service;

    [Authorize(Policy = "WorkOrders.View")]

    public async Task<IActionResult> Index()
    {
        try { return View(await _service.GetWorkOrdersAsync()); }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return View(new List<WorkOrderDto>()); }
    }

    [HttpGet]
    [Authorize(Policy = "WorkOrders.Create")]
    public async Task<IActionResult> Create()
    {
        try {
            ViewBag.Products = await _service.GetProductsAsync();
            return View(new WorkOrderCreateDto());
        } catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "WorkOrders.Create")]
    public async Task<IActionResult> Create(WorkOrderCreateDto dto)
    {
        try {
            ViewBag.Products = await _service.GetProductsAsync();
            if (!ModelState.IsValid) return View(dto);
            var created = await _service.CreateWorkOrderAsync(dto);
            TempData["SuccessMessage"] = $"工單 {created.WorkOrderNo} 建立成功；庫存尚未扣除。";
            return RedirectToAction(nameof(Index));
        } catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [HttpGet]
    [Authorize(Policy = "WorkOrders.Update")]
    public async Task<IActionResult> Edit(int id)
    {
        try {
            var item = await _service.GetWorkOrderAsync(id);
            if (item == null) return NotFound();
            if (item.Status != "Planned") {
                TempData["ErrorMessage"] = "只有尚未開工的工單可以修改。";
                return RedirectToAction(nameof(Details), new { id });
            }
            return View(new WorkOrderUpdateDto {
                PlannedQuantity = item.PlannedQuantity,
                PlannedStartDate = item.PlannedStartDate,
                PlannedEndDate = item.PlannedEndDate,
                Remark = item.Remark
            });
        } catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "WorkOrders.Update")]
    public async Task<IActionResult> Edit(int id, WorkOrderUpdateDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try {
            var updated = await _service.UpdateWorkOrderAsync(id, dto);
            TempData["SuccessMessage"] = $"工單 {updated.WorkOrderNo} 修改成功。";
            return RedirectToAction(nameof(Details), new { id });
        } catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [Authorize(Policy = "WorkOrders.View")]

    public async Task<IActionResult> Details(int id)
    {
        try {
            var item = await _service.GetWorkOrderAsync(id);
            if (item == null) return NotFound();
            return View(item);
        } catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Dispatch")]
    public async Task<IActionResult> Issue(int id, WorkOrderQuantityDto dto)
        => await RunAction(id, "issue", dto, "領料成功。");
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Production.Report")]
    public async Task<IActionResult> Consume(int id, WorkOrderQuantityDto dto)
        => await RunAction(id, "consume", dto, "耗用數量登記成功。");
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "WorkOrders.Cancel")]
    public async Task<IActionResult> Cancel(int id)
        => await RunAction(id, "cancel", null, "工單已取消；未耗用的已領物料已退回庫存。");
    private async Task<IActionResult> RunAction(int id, string action, object? payload, string success)
    {
        try {
            await _service.WorkOrderActionAsync(id, action, payload);
            TempData["SuccessMessage"] = success;
        } catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }
}
