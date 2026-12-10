using Microsoft.AspNetCore.Authorization;
using MES.API.Models;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductMaterialController : ControllerBase
    {
        private readonly IProductMaterialService _service;

        public ProductMaterialController(IProductMaterialService service) =>
            _service = service;

        [Authorize(Policy = "BOM.View")]
        [HttpGet("product/{productCode}")]
        public async Task<IActionResult> GetByProductCode(string productCode) =>
            Ok(await _service.GetByProductCodeAsync(productCode));

        [Authorize(Policy = "BOM.View")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null
                ? NotFound(new { message = "找不到 BOM 明細。" })
                : Ok(item);
        }

        [Authorize(Policy = "BOM.Manage")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductMaterial item)
        {
            var result = await _service.CreateAsync(item);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [Authorize(Policy = "BOM.Manage")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductMaterial item)
        {
            var result = await _service.UpdateAsync(id, item);
            return result == null
                ? NotFound(new { message = "找不到 BOM 明細。" })
                : Ok(result);
        }

        [Authorize(Policy = "BOM.Manage")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result ? NoContent()
                : NotFound(new { message = "找不到 BOM 明細。" });
        }
    }
}
