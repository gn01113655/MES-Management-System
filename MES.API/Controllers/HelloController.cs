using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [Authorize(Policy = "Dashboard.View")]
        [HttpGet]
        public string GetMES() => "Welcome to MES System";

        // 舊版示範用工單 API：使用獨立 DTO，避免與正式工單資料表模型混用。
        [Authorize(Policy = "WorkOrders.View")]
        [HttpGet("workorder")]
        public LegacyWorkOrderDto GetWorkOrder() => new()
        {
            WorkOrderNo = "WO001",
            ProductName = "PCB-A",
            Quantity = 500
        };

        [Authorize(Policy = "WorkOrders.Create")]
        [HttpPost("workorder")]
        public ActionResult<LegacyWorkOrderDto> CreateWorkOrder([FromBody] LegacyWorkOrderDto order)
            => Ok(order);
    }

    public class LegacyWorkOrderDto
    {
        public string WorkOrderNo { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
