using MES.Web.Models; using MES.Web.Services; using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;
[Authorize]
public class EquipmentFaultsController:Controller
{
 private readonly EquipmentFaultService _service; public EquipmentFaultsController(EquipmentFaultService s)=>_service=s;
 [Authorize(Policy = "Equipment.View")]
 public async Task<IActionResult> Index(){try{return View(await _service.GetAll());}catch(Exception e){TempData["ErrorMessage"]=e.Message;return View(new List<EquipmentFaultDto>());}}
 [HttpGet] public async Task<IActionResult> Create(){try{ViewBag.Equipments=(await _service.GetEquipments()).Where(x=>x.Status!="Disabled").ToList();return View(new EquipmentFaultDto());}catch(Exception e){TempData["ErrorMessage"]=e.Message;return RedirectToAction(nameof(Index));}}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(EquipmentFaultDto dto){if(!ModelState.IsValid){ViewBag.Equipments=await _service.GetEquipments();return View(dto);}try{await _service.Create(dto);TempData["SuccessMessage"]="設備故障通報建立成功。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);ViewBag.Equipments=await _service.GetEquipments();return View(dto);}}
 [HttpGet] public IActionResult Start(int id)=>View(new EquipmentFaultStartViewModel{Id=id});
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Start(EquipmentFaultStartViewModel vm){if(!ModelState.IsValid)return View(vm);try{await _service.Action(vm.Id,"start",vm);TempData["SuccessMessage"]="維修已開始，設備狀態已切換為維修中。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);return View(vm);}}
 [HttpGet] public IActionResult Complete(int id)=>View(new EquipmentFaultCompleteViewModel{Id=id});
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Complete(EquipmentFaultCompleteViewModel vm){if(!ModelState.IsValid)return View(vm);try{await _service.Action(vm.Id,"complete",vm);TempData["SuccessMessage"]="維修完成，設備已恢復閒置。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);return View(vm);}}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Cancel(int id){try{await _service.Action(id,"cancel");TempData["SuccessMessage"]="故障通報已取消。";}catch(Exception e){TempData["ErrorMessage"]=e.Message;}return RedirectToAction(nameof(Index));}
}
