using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaterialTransactionController : ControllerBase
    {
        private readonly IMaterialTransactionService _service;

        public MaterialTransactionController(IMaterialTransactionService service) =>
            _service = service;

        [Authorize(Policy = "Materials.View")]
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());

        [Authorize(Policy = "Materials.View")]
        [HttpGet("material/{materialCode}")]
        public async Task<IActionResult> GetByMaterialCode(string materialCode) =>
            Ok(await _service.GetByMaterialCodeAsync(materialCode));

        [Authorize(Policy = "Materials.Transactions.Manage")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateMaterialTransactionRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetAll), null, result);
        }
    }
}
