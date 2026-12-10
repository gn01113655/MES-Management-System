using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class InventoryAnalysisController : Controller
{
    private readonly InventoryAnalysisService _service;
    public InventoryAnalysisController(InventoryAnalysisService service) => _service = service;

    [Authorize(Policy = "Reports.Inventory.View")]

    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        var vm = new InventoryAnalysisViewModel { StartDate = start, EndDate = end };
        if (start > end) vm.ErrorMessage = "開始日期不可晚於結束日期。";
        else
        {
            try { vm.Summary = await _service.GetAsync(start, end); }
            catch (Exception ex) { vm.ErrorMessage = ex.Message; }
        }
        return View(vm);
    }
}
