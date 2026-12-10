
using Microsoft.AspNetCore.Authorization;
using MES.API.Models;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialController : ControllerBase
    {
        private readonly IMaterialService _materialService;

        public MaterialController(IMaterialService materialService)
        {
            _materialService = materialService;
        }

        // GET: api/Material
        [Authorize(Policy = "Materials.View")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var materials = await _materialService.GetAllAsync();

            return Ok(materials);
        }

        // GET: api/Material/M001
        [Authorize(Policy = "Materials.View")]
        [HttpGet("{materialCode}")]
        public async Task<IActionResult> GetByCode(string materialCode)
        {
            var material =
                await _materialService.GetByCodeAsync(materialCode);

            if (material == null)
            {
                return NotFound(new
                {
                    message = "找不到此物料資料。"
                });
            }

            return Ok(material);
        }

        // POST: api/Material
        [Authorize(Policy = "Materials.Manage")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] Material material)
        {
            try
            {
                var result =
                    await _materialService.CreateAsync(material);

                return CreatedAtAction(
                    nameof(GetByCode),
                    new { materialCode = result.MaterialCode },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Material/M001
        [Authorize(Policy = "Materials.Manage")]
        [HttpPut("{materialCode}")]
        public async Task<IActionResult> Update(
            string materialCode,
            [FromBody] Material material)
        {
            try
            {
                var result = await _materialService.UpdateAsync(
                    materialCode, material);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "找不到此物料資料。"
                    });
                }

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PATCH: api/Material/M001/deactivate
        [Authorize(Policy = "Materials.Manage")]
        [HttpPatch("{materialCode}/deactivate")]
        public async Task<IActionResult> Deactivate(string materialCode)
        {
            var result =
                await _materialService.DeactivateAsync(materialCode);

            if (!result)
            {
                return NotFound(new
                {
                    message = "找不到此物料資料。"
                });
            }

            return Ok(new
            {
                message = "物料已成功停用。"
            });
        }
    }
}
