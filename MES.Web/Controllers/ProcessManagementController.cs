using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class ProcessManagementController : Controller
{
    private readonly ProcessManagementService _service;
    private readonly MaterialManagementService _data;
    public ProcessManagementController(ProcessManagementService service, MaterialManagementService data)
    { _service=service; _data=data; }

    [Authorize(Policy = "Processes.Manage")]

    public async Task<IActionResult> Workstations()
    {
        try { return View(await _service.GetWorkstationsAsync()); }
        catch(Exception ex) { TempData["ErrorMessage"]=ex.Message; return View(new List<WorkstationDto>()); }
    }
    [HttpGet] public IActionResult CreateWorkstation() => View("WorkstationForm", new WorkstationDto());
    [HttpGet] public async Task<IActionResult> EditWorkstation(string id)
    {
        var row=(await _service.GetWorkstationsAsync()).FirstOrDefault(x=>x.WorkstationCode==id);
        return row==null ? NotFound() : View("WorkstationForm",row);
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> SaveWorkstation(WorkstationDto dto, bool isNew)
    {
        if(!ModelState.IsValid) return View("WorkstationForm",dto);
        try { await _service.SaveWorkstationAsync(dto,isNew); TempData["SuccessMessage"]="工作站資料已儲存。"; return RedirectToAction(nameof(Workstations)); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View("WorkstationForm",dto); }
    }

    [Authorize(Policy = "Processes.Manage")]

    public async Task<IActionResult> Processes()
    {
        try { return View(await _service.GetProcessesAsync()); }
        catch(Exception ex) { TempData["ErrorMessage"]=ex.Message; return View(new List<ProcessDto>()); }
    }
    [HttpGet] public IActionResult CreateProcess() => View("ProcessForm",new ProcessDto());
    [HttpGet] public async Task<IActionResult> EditProcess(string id)
    {
        var row=(await _service.GetProcessesAsync()).FirstOrDefault(x=>x.ProcessCode==id);
        return row==null ? NotFound() : View("ProcessForm",row);
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> SaveProcess(ProcessDto dto,bool isNew)
    {
        if(!ModelState.IsValid) return View("ProcessForm",dto);
        try { await _service.SaveProcessAsync(dto,isNew); TempData["SuccessMessage"]="製程資料已儲存。"; return RedirectToAction(nameof(Processes)); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View("ProcessForm",dto); }
    }

    [Authorize(Policy = "Processes.Manage")]

    public async Task<IActionResult> Routings()
    {
        try { return View(await _service.GetRoutingsAsync()); }
        catch(Exception ex) { TempData["ErrorMessage"]=ex.Message; return View(new List<ProductRoutingDto>()); }
    }
    [HttpGet] public async Task<IActionResult> CreateRouting()
    {
        await LoadRoutingOptions();
        return View(new ProductRoutingSaveDto { Steps=Enumerable.Range(1,5).Select(i=>new ProductRoutingStepInputDto{Sequence=i}).ToList() });
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> CreateRouting(ProductRoutingSaveDto dto)
    {
        dto.Steps=dto.Steps.Where(x=>!string.IsNullOrWhiteSpace(x.ProcessCode) && !string.IsNullOrWhiteSpace(x.WorkstationCode)).ToList();
        await LoadRoutingOptions();
        if(!ModelState.IsValid) return View(dto);
        try { await _service.SaveRoutingAsync(dto); TempData["SuccessMessage"]="產品製程途程版本已建立；舊工單快照不受影響。"; return RedirectToAction(nameof(Routings)); }
        catch(Exception ex) { ModelState.AddModelError("",ex.Message); return View(dto); }
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> DeactivateRouting(int id)
    {
        try { await _service.DeactivateRoutingAsync(id); TempData["SuccessMessage"]="已停用此製程途程。"; }
        catch(Exception ex) { TempData["ErrorMessage"]=ex.Message; }
        return RedirectToAction(nameof(Routings));
    }
    private async Task LoadRoutingOptions()
    {
        ViewBag.Products=await _data.GetProductsAsync();
        ViewBag.Processes=await _service.GetProcessesAsync();
        ViewBag.Workstations=await _service.GetWorkstationsAsync();
    }
}
