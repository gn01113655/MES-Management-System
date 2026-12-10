using MES.Web.Models;using MES.Web.Services;using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;
[Authorize]
public class QualityController:Controller {private readonly QualityManagementService _q;private readonly ProcessManagementService _p;private readonly MaterialManagementService _m;public QualityController(QualityManagementService q,ProcessManagementService p,MaterialManagementService m){_q=q;_p=p;_m=m;}
 [Authorize(Policy = "Quality.Inspect")]
 public async Task<IActionResult> Index(){try{ViewBag.Items=await _q.Items();ViewBag.Specs=await _q.Specs();ViewBag.Records=await _q.Records();}catch(Exception e){TempData["ErrorMessage"]=e.Message;ViewBag.Items=new List<InspectionItemDto>();ViewBag.Specs=new List<InspectionSpecificationDto>();ViewBag.Records=new List<InspectionRecordDto>();}return View();}
 [HttpGet]public async Task<IActionResult> CreateInspection(){await LoadInspectionOptions();return View(new InspectionRecordCreateDto());}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> CreateInspection(InspectionRecordCreateDto d){try{await _q.CreateRecord(d);TempData["SuccessMessage"]="IPQC 檢驗紀錄已新增。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);await LoadInspectionOptions();return View(d);}}
 private async Task LoadInspectionOptions(){ViewBag.WorkOrders=await _q.WorkOrders();ViewBag.Specs=await _q.Specs();}

 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> SaveItem(InspectionItemDto d){try{await _q.SaveItem(d,d.Id==0);TempData["SuccessMessage"]="檢驗項目已儲存。";}catch(Exception e){TempData["ErrorMessage"]=e.Message;}return RedirectToAction(nameof(Index));}
 [HttpGet]public async Task<IActionResult> CreateSpecification(){ViewBag.Items=await _q.Items();ViewBag.Processes=await _p.GetProcessesAsync();ViewBag.Products=await _m.GetProductsAsync();return View(new InspectionSpecificationSaveDto());}
 [HttpPost,ValidateAntiForgeryToken]public async Task<IActionResult> CreateSpecification(InspectionSpecificationSaveDto d){try{await _q.SaveSpec(d);TempData["SuccessMessage"]="IPQC 檢驗規格已建立。";return RedirectToAction(nameof(Index));}catch(Exception e){ModelState.AddModelError("",e.Message);ViewBag.Items=await _q.Items();ViewBag.Processes=await _p.GetProcessesAsync();ViewBag.Products=await _m.GetProductsAsync();return View(d);}}

 [HttpGet]
 [Authorize(Policy = "Quality.Abnormality.View")]
 public async Task<IActionResult> Abnormalities()
 {
     try { return View(await _q.Abnormalities()); }
     catch (Exception e) { TempData["ErrorMessage"] = e.Message; return View(new List<QualityAbnormalityDto>()); }
 }

 [HttpGet]
 [Authorize(Policy = "Quality.Abnormality.View")]
 public async Task<IActionResult> AbnormalityDetails(int id)
 {
     try
     {
         var item = await _q.Abnormality(id);
         if (item == null) return NotFound();
         item.Actions = await _q.AbnormalityActions(id);
         item.Reinspections = await _q.Reinspections(id);
         return View(item);
     }
     catch (Exception e) { TempData["ErrorMessage"] = e.Message; return RedirectToAction(nameof(Abnormalities)); }
 }

 [HttpPost, ValidateAntiForgeryToken]
 [Authorize(Policy = "Quality.Abnormality.Manage")]
 public async Task<IActionResult> UpdateAbnormalityStatus(int id, string status)
 {
     try { await _q.UpdateAbnormalityStatus(id, status); TempData["SuccessMessage"] = "異常單狀態已更新。"; }
     catch (Exception e) { TempData["ErrorMessage"] = e.Message; }
     return RedirectToAction(nameof(AbnormalityDetails), new { id });
 }

 [HttpPost, ValidateAntiForgeryToken]
 [Authorize(Policy = "Quality.Abnormality.Manage")]
 public async Task<IActionResult> AddAbnormalityAction(int id, QualityAbnormalityActionCreateDto dto)
 {
     try { await _q.AddAbnormalityAction(id, dto); TempData["SuccessMessage"] = "異常處置已新增。"; }
     catch (Exception e) { TempData["ErrorMessage"] = e.Message; }
     return RedirectToAction(nameof(AbnormalityDetails), new { id });
 }

 [HttpPost, ValidateAntiForgeryToken]
 [Authorize(Policy = "Quality.Abnormality.Manage")]
 public async Task<IActionResult> AddReinspection(int id, QualityReinspectionCreateDto dto)
 {
     try { await _q.AddReinspection(id, dto); TempData["SuccessMessage"] = "複驗紀錄已新增，異常單狀態依複驗結果更新。"; }
     catch (Exception e) { TempData["ErrorMessage"] = e.Message; }
     return RedirectToAction(nameof(AbnormalityDetails), new { id });
 }

}
