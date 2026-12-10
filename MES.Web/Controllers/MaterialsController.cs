using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class MaterialsController : Controller
{
    private readonly MaterialManagementService _service;
    public MaterialsController(MaterialManagementService service) => _service = service;

    [Authorize(Policy = "Materials.View")]

    public async Task<IActionResult> Index(string? keyword, string? type, string? status)
    {
        try
        {
            var items = await _service.GetMaterialsAsync();
            if (!string.IsNullOrWhiteSpace(keyword))
                items = items.Where(x => x.MaterialCode.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || x.MaterialName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(type)) items = items.Where(x => x.MaterialType == type).ToList();
            if (status == "active") items = items.Where(x => x.IsActive).ToList();
            if (status == "inactive") items = items.Where(x => !x.IsActive).ToList();
            ViewBag.Keyword = keyword; ViewBag.Type = type; ViewBag.Status = status;
            return View(items);
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return View(new List<MaterialDto>()); }
    }

    [HttpGet]
    [Authorize(Policy = "Materials.Manage")]
    public IActionResult Create() => View("Edit", new MaterialDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Materials.Manage")]
    public async Task<IActionResult> Create(MaterialDto dto)
    {
        if (!ModelState.IsValid) return View("Edit", dto);
        try { await _service.SaveMaterialAsync(dto, true); TempData["SuccessMessage"] = "物料新增成功。"; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View("Edit", dto); }
    }

    [HttpGet]
    [Authorize(Policy = "Materials.Manage")]
    public async Task<IActionResult> Edit(string id)
    {
        try
        {
            var item = await _service.GetMaterialAsync(id);
            return item == null ? NotFound() : View(item);
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Materials.Manage")]
    public async Task<IActionResult> Edit(string id, MaterialDto dto)
    {
        if (!ModelState.IsValid) return View(dto);
        try { dto.MaterialCode = id; await _service.SaveMaterialAsync(dto, false); TempData["SuccessMessage"] = "物料修改成功。"; return RedirectToAction(nameof(Index)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Materials.Manage")]
    public async Task<IActionResult> Deactivate(string id)
    {
        try { await _service.DeactivateMaterialAsync(id); TempData["SuccessMessage"] = "物料已停用。"; }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
