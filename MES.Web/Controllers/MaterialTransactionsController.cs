using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class MaterialTransactionsController : Controller
{
    private readonly MaterialManagementService _service;
    public MaterialTransactionsController(MaterialManagementService service) => _service = service;

    [Authorize(Policy = "Materials.View")]

    public async Task<IActionResult> Index(string? materialCode)
    {
        try
        {
            var rows = await _service.GetTransactionsAsync(materialCode);
            ViewBag.MaterialCode = materialCode;
            return View(rows);
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return View(new List<MaterialTransactionDto>()); }
    }

    [HttpGet]
    [Authorize(Policy = "Materials.Transactions.Manage")]
    public async Task<IActionResult> Create()
    {
        try { ViewBag.Materials = (await _service.GetMaterialsAsync()).Where(x => x.IsActive).ToList(); return View(new MaterialTransactionCreateDto()); }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Materials.Transactions.Manage")]
    public async Task<IActionResult> Create(MaterialTransactionCreateDto dto)
    {
        try
        {
            ViewBag.Materials = (await _service.GetMaterialsAsync()).Where(x => x.IsActive).ToList();
            if (!ModelState.IsValid) return View(dto);
            if (dto.Quantity == 0) { ModelState.AddModelError(nameof(dto.Quantity), "異動數量不可為 0。"); return View(dto); }
            if ((dto.TransactionType is "IN" or "OUT") && dto.Quantity < 0)
            { ModelState.AddModelError(nameof(dto.Quantity), "入庫與出庫數量必須為正數。"); return View(dto); }
            await _service.CreateTransactionAsync(dto);
            TempData["SuccessMessage"] = "物料異動成功。";
            return RedirectToAction(nameof(Index), new { materialCode = dto.MaterialCode });
        }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }
}
