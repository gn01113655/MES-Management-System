
using Microsoft.AspNetCore.Mvc;
using MES.Web.Services;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers
{
    public class StockTransactionsController : Controller
    {
        private readonly StockTransactionService _service;

        public StockTransactionsController(
            StockTransactionService service)
        {
            _service = service;
        }

        // 查詢全部庫存異動紀錄
        [Authorize(Policy = "Reports.Inventory.View")]
        public async Task<IActionResult> Index()
        {
            var result = await _service.GetAllTransactionsAsync();

            return View(result);
        }

        // 查詢指定產品的庫存異動紀錄
        [Authorize(Policy = "Reports.Inventory.View")]
        public async Task<IActionResult> Search(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
            {
                return RedirectToAction(nameof(Index));
            }

            var result = await _service
                .GetTransactionsByProductCodeAsync(productCode);

            ViewBag.ProductCode = productCode;

            return View("Index", result);
        }
    }
}
