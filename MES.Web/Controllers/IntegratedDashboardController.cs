using System.IO.Compression;
using System.Text;
using System.Xml;
using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class IntegratedDashboardController : Controller
{
    private readonly ReportingService _production;
    private readonly QualityAnalysisService _quality;
    private readonly EquipmentAnalysisService _equipment;
    private readonly InventoryAnalysisService _inventory;
    private readonly WorkOrderAnalysisService _workOrders;
    private readonly ILogger<IntegratedDashboardController> _logger;

    public IntegratedDashboardController(ReportingService production, QualityAnalysisService quality,
        EquipmentAnalysisService equipment, InventoryAnalysisService inventory, WorkOrderAnalysisService workOrders,
        ILogger<IntegratedDashboardController> logger)
    {
        _production = production; _quality = quality; _equipment = equipment;
        _inventory = inventory; _workOrders = workOrders; _logger = logger;
    }

    private async Task<IntegratedDashboardViewModel> BuildAsync(DateTime start, DateTime end)
    {
        var vm = new IntegratedDashboardViewModel { StartDate = start.Date, EndDate = end.Date };

        async Task Load(string name, Func<Task> action, Action markLoaded)
        {
            try
            {
                await action();
                markLoaded();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "綜合管理儀表板的 {Module} 模組載入失敗", name);
                vm.Warnings.Add($"{name}載入失敗：{ex.Message}");
            }
        }

        await Load("生產績效", async () => { vm.Production = await _production.GetProductionAsync(start, end); },
            () => vm.ProductionLoaded = true);
        await Load("品質分析", async () => { vm.Quality = await _quality.GetAsync(start, end); },
            () => vm.QualityLoaded = true);
        await Load("設備分析", async () => { vm.Equipment = await _equipment.GetAsync(start, end, null); },
            () => vm.EquipmentLoaded = true);
        await Load("庫存分析", async () => { vm.Inventory = await _inventory.GetAsync(start, end); },
            () => vm.InventoryLoaded = true);
        await Load("工單分析", async () => { vm.WorkOrders = await _workOrders.GetAsync(start, end); },
            () => vm.WorkOrdersLoaded = true);

        return vm;
    }

    private static bool IsInvalidRange(DateTime start, DateTime end) =>
        start > end || (end - start).TotalDays > 366;

    [Authorize(Policy = "Dashboard.View")]

    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        ViewBag.StartDate = start.ToString("yyyy-MM-dd");
        ViewBag.EndDate = end.ToString("yyyy-MM-dd");
        if (IsInvalidRange(start, end))
        {
            var message = start > end ? "開始日期不可晚於結束日期。" : "查詢區間不可超過 366 天。";
            ModelState.AddModelError("", message);
            return View(new IntegratedDashboardViewModel { StartDate = start, EndDate = end, Warnings = { message } });
        }
        return View(await BuildAsync(start,end));
    }

    [Authorize(Policy = "Dashboard.View")]

    public async Task<IActionResult> ExportExcel(DateTime? startDate, DateTime? endDate)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        if (IsInvalidRange(start, end)) return BadRequest(start > end ? "開始日期不可晚於結束日期。" : "查詢區間不可超過 366 天。");
        var vm = await BuildAsync(start, end);
        if (vm.HasWarnings)
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                "部分報表資料載入失敗，為避免匯出不完整或誤導性數據，已取消 Excel 匯出。請先確認儀表板的資料載入提醒。");
        var rows = new List<(string Label, string Value)> {
            ("MES 綜合管理報表", $"{start:yyyy-MM-dd} ~ {end:yyyy-MM-dd}"),
            ("生產工單數", vm.Production.WorkOrderCount.ToString()),
            ("生產計畫數量", vm.Production.PlannedQuantity.ToString()),
            ("生產報工數量", vm.Production.ReportedQuantity.ToString()),
            ("生產良品數", vm.Production.GoodQuantity.ToString()),
            ("生產不良數", vm.Production.DefectQuantity.ToString()),
            ("生產達成率(%)", vm.Production.AchievementRate.ToString("0.00")),
            ("生產良率(%)", vm.Production.YieldRate.ToString("0.00")),
            ("檢驗筆數", vm.Quality.InspectionCount.ToString()),
            ("檢驗通過筆數", vm.Quality.PassCount.ToString()),
            ("檢驗不合格筆數", vm.Quality.FailCount.ToString()),
            ("檢驗通過率(%)", vm.Quality.PassRate.ToString("0.00")),
            ("品質異常總數", vm.Quality.AbnormalityCount.ToString()),
            ("未結品質異常", vm.Quality.OpenAbnormalityCount.ToString()),
            ("設備稼動率(%)", vm.Equipment.UtilizationRate.ToString("0.00")),
            ("設備故障次數", vm.Equipment.FaultCount.ToString()),
            ("故障停機(小時)", vm.Equipment.FaultDowntimeHours.ToString("0.00")),
            ("設備 OEE", vm.Equipment.OeeRate.HasValue ? vm.Equipment.OeeRate.Value.ToString("0.00") + "%" : "資料不足"),
            ("設備 OEE 績效率(%)", vm.Equipment.OeePerformanceRate.HasValue ? vm.Equipment.OeePerformanceRate.Value.ToString("0.00") : "資料不足"),
            ("設備 OEE 績效率狀態", vm.Equipment.OeePerformanceWarning ? "異常：超過 100%，保留原始值，需確認工時與報工資料" : vm.Equipment.OeePerformanceRate.HasValue ? "正常" : "資料不足"),
            ("啟用物料數", vm.Inventory.MaterialCount.ToString()),
            ("低庫存物料數", vm.Inventory.LowStockCount.ToString()),
            ("物料異動筆數", vm.Inventory.TransactionCount.ToString()),
            ("工單總數", vm.WorkOrders.TotalOrders.ToString()),
            ("生產中工單", vm.WorkOrders.InProgressOrders.ToString()),
            ("逾期未結工單", vm.WorkOrders.OverdueOrders.ToString()),
            ("工單數量達成率(%)", vm.WorkOrders.CompletionRate.ToString("0.00")),
            ("庫存價值", vm.Inventory.InventoryValue.HasValue ? vm.Inventory.InventoryValue.Value.ToString("0.00") : "資料不足（未建立單位成本）")
        };
        var bytes = CreateXlsx(rows);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"MES_Integrated_Report_{start:yyyyMMdd}_{end:yyyyMMdd}.xlsx");
    }

    [Authorize(Policy = "Dashboard.View")]

    public async Task<IActionResult> Print(DateTime? startDate, DateTime? endDate)
    {
        var end = (endDate ?? DateTime.Today).Date;
        var start = (startDate ?? end.AddDays(-29)).Date;
        if (IsInvalidRange(start, end)) return BadRequest(start > end ? "開始日期不可晚於結束日期。" : "查詢區間不可超過 366 天。");
        return View(await BuildAsync(start,end));
    }

    private static byte[] CreateXlsx(List<(string Label, string Value)> rows)
    {
        using var ms = new MemoryStream();
        using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Add(string path, string xml)
            {
                var entry = archive.CreateEntry(path, CompressionLevel.Optimal);
                using var stream = entry.Open();
                var data = new UTF8Encoding(false).GetBytes(xml);
                stream.Write(data,0,data.Length);
            }
            Add("[Content_Types].xml", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>""");
            Add("_rels/.rels", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
            Add("xl/workbook.xml", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="綜合管理報表" sheetId="1" r:id="rId1"/></sheets></workbook>""");
            Add("xl/_rels/workbook.xml.rels", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>""");
            var sb = new StringBuilder("""<?xml version="1.0" encoding="UTF-8" standalone="yes"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetViews><sheetView workbookViewId="0"><pane ySplit="1" topLeftCell="A2" activePane="bottomLeft" state="frozen"/></sheetView></sheetViews><cols><col min="1" max="1" width="28" customWidth="1"/><col min="2" max="2" width="36" customWidth="1"/></cols><sheetData>""");
            for (int i=0;i<rows.Count;i++)
            {
                var r=i+1; sb.Append($"<row r=\"{r}\">");
                AppendCell(sb,$"A{r}",rows[i].Label);
                AppendCell(sb,$"B{r}",rows[i].Value);
                sb.Append("</row>");
            }
            sb.Append("</sheetData></worksheet>");
            Add("xl/worksheets/sheet1.xml",sb.ToString());
        }
        return ms.ToArray();
    }
    private static void AppendCell(StringBuilder sb,string address,string value)
    {
        sb.Append("<c r=\"").Append(address).Append("\" t=\"inlineStr\"><is><t xml:space=\"preserve\">")
          .Append(System.Security.SecurityElement.Escape(value)).Append("</t></is></c>");
    }
}
