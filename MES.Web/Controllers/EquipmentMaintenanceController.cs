using MES.Web.Models; using MES.Web.Services; using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;
[Authorize]
public class EquipmentMaintenanceController:Controller { private readonly EquipmentMaintenanceService _service; public EquipmentMaintenanceController(EquipmentMaintenanceService s)=>_service=s;
 [Authorize(Policy = "Equipment.View")]
 public async Task<IActionResult> Index(){try{return View(await _service.GetAll());}catch(Exception e){TempData["ErrorMessage"]=e.Message;return View(new List<EquipmentMaintenanceDto>());}}
 [HttpGet] public async Task<IActionResult> Create(){try{ViewBag.Equipments=(await _service.GetEquipments()).Where(x=>x.Status!="Disabled").ToList();return View(new EquipmentMaintenanceDto());}catch(Exception e){TempData["ErrorMessage"]=e.Message;return RedirectToAction(nameof(Index));}}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(EquipmentMaintenanceDto dto){if(!ModelState.IsValid){ViewBag.Equipments=await _service.GetEquipments();return View(dto);}try{await _service.Create(dto);TempData["SuccessMessage"]="設備保養排程建立成功。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);ViewBag.Equipments=await _service.GetEquipments();return View(dto);}}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Start(int id){try{await _service.Action(id,"start");TempData["SuccessMessage"]="保養已開始，設備狀態已切換為維修中。";}catch(Exception e){TempData["ErrorMessage"]=e.Message;}return RedirectToAction(nameof(Index));}
 [HttpGet] public IActionResult Complete(int id)=>View(new EquipmentMaintenanceCompleteViewModel{ });
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Complete(int id,EquipmentMaintenanceCompleteViewModel vm){if(!ModelState.IsValid)return View(vm);try{await _service.Action(id,"complete",vm);TempData["SuccessMessage"]="保養完成，設備已恢復閒置；若設定週期，系統已建立下次排程。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);return View(vm);}}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Cancel(int id){try{await _service.Action(id,"cancel");TempData["SuccessMessage"]="保養排程已取消。";}catch(Exception e){TempData["ErrorMessage"]=e.Message;}return RedirectToAction(nameof(Index));}
}
