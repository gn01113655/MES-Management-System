using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class EquipmentController : Controller
{
    private readonly MaterialManagementService _service;
    private readonly ProcessManagementService _process;

    public EquipmentController(
        MaterialManagementService service,
        ProcessManagementService process)
    {
        _service = service;
        _process = process;
    }

    [Authorize(Policy = "Equipment.View")]

    public async Task<IActionResult> Index()
    {
        try
        {
            return View(await _service.GetEquipmentsAsync());
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return View(new List<EquipmentDto>());
        }
    }

    [HttpGet]
    [Authorize(Policy = "Equipment.Manage")]
    public async Task<IActionResult> Create()
    {
        await LoadWorkstations();

        // 明確指定新增模式，不再依賴 EquipmentCode 是否為空白。
        ViewData["IsNew"] = true;

        return View("Form", new EquipmentDto());
    }

    [HttpGet]
    [Authorize(Policy = "Equipment.Manage")]
    public async Task<IActionResult> Edit(string id)
    {
        var row = (await _service.GetEquipmentsAsync())
            .FirstOrDefault(x => x.EquipmentCode == id);

        if (row == null)
            return NotFound();

        await LoadWorkstations();

        // 明確指定編輯模式。
        ViewData["IsNew"] = false;

        return View("Form", row);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Equipment.Manage")]
    public async Task<IActionResult> Save(EquipmentDto dto, bool isNew)
    {
        if (!ModelState.IsValid)
        {
            await LoadWorkstations();

            // 回傳表單時必須保留新增／編輯模式，否則 hidden input 可能變成空值。
            ViewData["IsNew"] = isNew;

            return View("Form", dto);
        }

        try
        {
            await _service.SaveEquipmentAsync(dto, isNew);

            TempData["SuccessMessage"] = isNew
                ? "設備新增成功。"
                : "設備資料更新成功。";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadWorkstations();

            // 儲存失敗回傳表單時，同樣保留模式。
            ViewData["IsNew"] = isNew;

            return View("Form", dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "Equipment.Manage")]
    public async Task<IActionResult> ChangeStatus(string code, string status)
    {
        try
        {
            await _service.ChangeEquipmentStatusAsync(code, status);
            TempData["SuccessMessage"] = "設備狀態更新成功。";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadWorkstations()
    {
        ViewBag.Workstations = await _process.GetWorkstationsAsync();
    }
}
