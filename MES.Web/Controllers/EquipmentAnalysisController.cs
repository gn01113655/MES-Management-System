using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class EquipmentAnalysisController : Controller
{
    private readonly EquipmentAnalysisService _service;
    public EquipmentAnalysisController(EquipmentAnalysisService service) => _service = service;

    [Authorize(Policy = "Reports.Equipment.View")]

    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string? equipmentCode)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        var vm = new EquipmentAnalysisViewModel { StartDate = start, EndDate = end, EquipmentCode = equipmentCode };
        try
        {
            vm.EquipmentOptions = await _service.GetEquipmentsAsync();
            vm.Summary = await _service.GetAsync(start, end, equipmentCode);
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        return View(vm);
    }
}
