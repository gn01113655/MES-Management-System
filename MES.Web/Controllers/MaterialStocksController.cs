using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class MaterialStocksController : Controller
{
    private readonly MaterialManagementService _service;
    public MaterialStocksController(MaterialManagementService service) => _service = service;

    [Authorize(Policy = "Materials.View")]

    public async Task<IActionResult> Index(bool lowOnly = false)
    {
        try
        {
            var stocks = await _service.GetStocksAsync(lowOnly ? "api/MaterialStock/low" : "api/MaterialStock");
            ViewBag.LowOnly = lowOnly;
            return View(stocks);
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return View(new List<MaterialStockDto>()); }
    }

    [HttpGet]
    [Authorize(Policy = "Materials.Manage")]
    public async Task<IActionResult> SafetyStock(string id)
    {
        try
        {
            var stock = await _service.GetStockAsync(id);
            if (stock == null) return NotFound();
            return View(new MaterialSafetyStockDto { SafetyStock = stock.SafetyStock });
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Materials.Manage")]
    public async Task<IActionResult> SafetyStock(string id, MaterialSafetyStockDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try { await _service.UpdateSafetyStockAsync(id, dto.SafetyStock); TempData["SuccessMessage"] = "安全庫存更新成功。"; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }
}
