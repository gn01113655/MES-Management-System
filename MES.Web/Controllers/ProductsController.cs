using MES.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using MES.Web.Services;
using MES.Web.Models;
using MES.Web.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductService _productService;

        //建構子注入
        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        // 顯示商品清單
        [Authorize(Policy = "Products.View")]
        public async Task<IActionResult> Index(
            string? productCode,
            string? productName,
            int page = 1)
        {
            // 取得全部商品
            List<ProductDto> products;

            try
            {
                products = await _productService.GetProductsAsync();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return View(new ProductSearchViewModel());
            }

            // 商品編號搜尋
            if (!string.IsNullOrWhiteSpace(productCode))
            {
                products = products
                    .Where(p => p.ProductCode.Contains(productCode))
                    .ToList();
            }

            // 商品名稱搜尋
            if (!string.IsNullOrWhiteSpace(productName))
            {
                products = products
                    .Where(p => p.ProductName.Contains(productName))
                    .ToList();
            }

            // 計算總筆數
            int totalCount = products.Count;

            // 每頁顯示 10 筆
            int pageSize = 10;

            // 計算總頁數
            int totalPages = (int)Math.Ceiling(
                totalCount / (double)pageSize
            );

            // 避免頁碼小於 1 或超過最大頁數
            int totalPageLimit = Math.Max(1, totalPages);
            page = Math.Clamp(page, 1, totalPageLimit);

            // 取得目前頁面的資料
            var pagedProducts = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // 建立 ViewModel
            var model = new ProductSearchViewModel
            {
                ProductCode = productCode,
                ProductName = productName,
                Products = pagedProducts,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(model);
        }

        // 顯示產品出庫表單
        [HttpGet]
        [Authorize(Policy = "Reports.Inventory.View")]
        public async Task<IActionResult> Issue()
        {
            var products = await _productService.GetProductsAsync();

            ViewBag.Products = products;

            // 產生本次出庫操作專用的 Key
            ViewBag.IdempotencyKey = Guid.NewGuid().ToString();

            return View(new ProductIssueDto());
        }

        // 接收產品出庫表單
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "Reports.Inventory.View")]
        public async Task<IActionResult> Issue(ProductIssueDto dto, string idempotencyKey)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _productService.GetProductsAsync();
                ViewBag.IdempotencyKey = idempotencyKey;
                return View(dto);
            }


            var errorMessage = await _productService.IssueProductAsync(
                dto,
                idempotencyKey
            );

            if (errorMessage != null)
            {
                ModelState.AddModelError(string.Empty, errorMessage);

                ViewBag.Products = await _productService.GetProductsAsync();
                ViewBag.IdempotencyKey = idempotencyKey;
                return View(dto);
            }

            TempData["SuccessMessage"] = "產品出庫成功！";

            return RedirectToAction(nameof(Index));
        }

        // 顯示新增商品表單
        [HttpGet]
        [Authorize(Policy = "Products.Create")]
        public IActionResult Create()
        {
            return View();
        }

        // 接收新增商品表單
        [HttpPost]
        [Authorize(Policy = "Products.Create")]
        public async Task<IActionResult> Create(CreateProductDto product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            var errorMessage = await _productService.CreateProductAsync(product);

            // 新增失敗
            if (errorMessage != null)
            {
                ModelState.AddModelError(string.Empty, errorMessage);
                return View(product);
            }

            // 新增成功
            return RedirectToAction(nameof(Index));
        }

        // 顯示商品編輯表單
        [HttpGet]
        [Authorize(Policy = "Products.Update")]
        public async Task<IActionResult> Edit(string id)
        {
            var products = await _productService.GetProductsAsync();

            var product = products.FirstOrDefault(
                p => p.ProductCode == id
            );

            if (product == null)
            {
                return NotFound();
            }

            var model = new UpdateProductDto
            {
                ProductName = product.ProductName,
                StockQuantity = product.StockQuantity,
                 RowVersion = product.RowVersion
            };

            ViewBag.ProductCode = id;

            return View(model);
        }



        [HttpPost]
        [Authorize(Policy = "Products.Update")]
        public async Task<IActionResult> Edit(string id, UpdateProductDto product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductCode = id;
                return View(product);
            }

            var errorMessage = await _productService.UpdateProductAsync(id, product);

            if (errorMessage == null)
            {
                return RedirectToAction(nameof(Index));
            }

            // 顯示 API 回傳的錯誤訊息
            ModelState.AddModelError(string.Empty, errorMessage);

            // 保留商品編號
            ViewBag.ProductCode = id;

            // 判斷是否為並行衝突
            if (errorMessage.Contains("已被其他使用者修改"))
            {
                ViewBag.ConcurrencyConflict = true;
            }

            return View(product);
        }



        // 刪除商品
        [HttpPost]
        [Authorize(Policy = "Products.Delete")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest();
            }

            var success = await _productService.DeleteProductAsync(id);

            if (success)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "刪除商品失敗，請稍後再試。";

            return RedirectToAction(nameof(Index));
        }
    }
}
