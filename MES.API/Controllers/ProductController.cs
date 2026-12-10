using Microsoft.AspNetCore.Authorization;
using MES.API.DTOs;
using MES.API.Mappings;
using MES.API.Models;
using MES.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace MES.API.Controllers
{
    [ApiController]
    //api路由
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        //加入ProductService
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // 新增商品到 Product
        [Authorize(Policy = "Products.Create")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductCreateDto dto)
        {
            try
            {
                Product product = new Product();

                product.ProductCode = dto.ProductCode;
                product.ProductName = dto.ProductName;
                product.StockQuantity = dto.StockQuantity;

                var result = await _productService.CreateProduct(product);

                var response = ProductMapping.ToResponseDto(result);

                return CreatedAtAction(
                    nameof(GetProduct),
                    new { id = result.ProductCode },
                    response
                );
            }
            catch (Exception ex)
            {
                return Conflict(ex.Message);
            }
        }

        //查詢product所有商品
        [Authorize(Policy = "Products.View")]
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetAllProducts();
            // 使用 Mapping 將 Model 轉換成 DTO
            var result = products
                .Select(p => ProductMapping.ToResponseDto(p))
                .ToList();

            return Ok(result);
        }

        // 查詢特定編號商品
        [Authorize(Policy = "Products.View")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(string id)
        {
            var product = await _productService.GetProductById(id);

            if (product == null)
                return NotFound("找不到商品");

            var dto = ProductMapping.ToResponseDto(product);

            return Ok(dto);
        }

        //修改商品資料
        [Authorize(Policy = "Products.Update")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(string id, ProductUpdateDto dto)
        {
            Product product = new Product();

            product.ProductName = dto.ProductName;
            product.StockQuantity = dto.StockQuantity;
            product.RowVersion = dto.RowVersion;

            var result = await _productService.UpdateProduct(id, product);

            if (result == null)
            {
                return NotFound("找不到商品");
            }
            var response = ProductMapping.ToResponseDto(result);

            return Ok(response);
        }

        //刪除產品
        [Authorize(Policy = "Products.Delete")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            var result = await _productService.DeleteProduct(id);

            if (result == false)
                return NotFound("找不到商品");

            return NoContent();
        }

        // 查詢低庫存商品
        [Authorize(Policy = "Products.View")]
        [HttpGet("low-stock")]
        public async Task<IActionResult> GetLowStockProducts()
        {
            var products = await _productService.GetLowStockProducts();

            var result = products
                .Select(ProductMapping.ToResponseDto)
                .ToList();

            return Ok(result);
        }

        //商品數量加總
        [Authorize(Policy = "Products.View")]
        [HttpGet("stock-group-summary")]
        public async Task<IActionResult> GetStockGroupSummary()
        {
            var result = await _productService.GetStockGroupSummary();

            return Ok(result);
        }

        //出貨檢查扣庫存
        [Authorize(Policy = "Products.Update")]
        [HttpPost("issue")]
        public async Task<IActionResult> IssueProduct(
        ProductIssueDto dto,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                return BadRequest(new
                {
                    message = "請提供 Idempotency-Key。"
                });
            }

            var result = await _productService.IssueProduct(
                dto.ProductCode,
                dto.IssueQuantity,
                idempotencyKey);

            var response = ProductMapping.ToResponseDto(result);

            return Ok(response);
        }

        //庫存彙總
        [Authorize(Policy = "Reports.Inventory.View")]
        [HttpGet("inventory-summary")]
        public async Task<IActionResult> GetInventorySummary()
        {
            var result = await _productService.GetInventorySummary();

            return Ok(result);
        }

        //入庫API
        [Authorize(Policy = "Products.Update")]
        [HttpPost("receive")]
        public async Task<IActionResult> ReceiveProduct(ProductReceiptDto dto)
        {
            var result = await _productService.ReceiveProduct(
                dto.ProductCode,
                dto.ReceiptQuantity);

            var response = ProductMapping.ToResponseDto(result);

            return Ok(response);
        }
    }
}