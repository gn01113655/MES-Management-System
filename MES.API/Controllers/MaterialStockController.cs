using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialStockController : ControllerBase
    {
        private readonly IMaterialStockService _service;

        public MaterialStockController(IMaterialStockService service) =>
            _service = service;

        [Authorize(Policy = "Materials.View")]
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());

        [Authorize(Policy = "Materials.View")]
        [HttpGet("low")]
        public async Task<IActionResult> GetLowStock() =>
            Ok(await _service.GetLowStockAsync());

        [Authorize(Policy = "Materials.View")]
        [HttpGet("{materialCode}")]
        public async Task<IActionResult> GetByMaterialCode(string materialCode)
        {
            var stock = await _service.GetByMaterialCodeAsync(materialCode);
            return stock == null
                ? NotFound(new { message = "找不到物料庫存資料。" })
                : Ok(stock);
        }

        [Authorize(Policy = "Materials.Manage")]
        [HttpPut("{materialCode}/safety-stock")]
        public async Task<IActionResult> UpdateSafetyStock(
            string materialCode,
            [FromBody] UpdateMaterialSafetyStockRequest request)
        {
            var stock = await _service.UpdateSafetyStockAsync(
                materialCode, request.SafetyStock);

            return stock == null
                ? NotFound(new { message = "找不到物料庫存資料，請先完成一次入庫或庫存異動。" })
                : Ok(stock);
        }
    }
}
