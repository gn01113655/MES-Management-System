
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MES.API.Services.Interfaces;

namespace MES.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockTransactionController : ControllerBase
    {
        private readonly IStockTransactionService _service;

        public StockTransactionController(
            IStockTransactionService service)
        {
            _service = service;
        }

        [Authorize(Policy = "Reports.Inventory.View")]
        [HttpGet("{productCode}")]
        public async Task<IActionResult> GetTransactions(
            string productCode)
        {
            var result = await _service
                .GetTransactionsByProductCode(productCode);

            return Ok(result);
        }

        // 查詢全部庫存異動紀錄
        [Authorize(Policy = "Reports.Inventory.View")]
        [HttpGet]
        public async Task<IActionResult> GetAllTransactions()
        {
            var result = await _service.GetAllTransactions();

            return Ok(result);
        }

    }
}
