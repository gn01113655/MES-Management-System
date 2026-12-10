using MES.Web.Models;
using MES.Web.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
namespace MES.Web.Controllers;

[Authorize]
public class ProductMaterialsController : Controller
{
    private readonly MaterialManagementService _service;
    public ProductMaterialsController(MaterialManagementService service) => _service = service;

    [Authorize(Policy = "BOM.View")]

    public async Task<IActionResult> Index(string? productCode)
    {
        try
        {
            ViewBag.Products = await _service.GetProductsAsync();
            ViewBag.SelectedProduct = productCode;
            var rows = string.IsNullOrWhiteSpace(productCode)
                ? new List<ProductMaterialDto>()
                : await _service.GetBomAsync(productCode);
            return View(rows);
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; ViewBag.Products = new List<ProductDto>(); return View(new List<ProductMaterialDto>()); }
    }

    [HttpGet]
    [Authorize(Policy = "BOM.Manage")]
    public async Task<IActionResult> Create(string? productCode)
    {
        await LoadOptions();
        return View(new ProductMaterialEditDto { ProductCode = productCode ?? "", RequiredQuantity = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "BOM.Manage")]
    public async Task<IActionResult> Create(ProductMaterialEditDto dto)
    {
        await LoadOptions();
        if (!ModelState.IsValid) return View(dto);
        try { await _service.SaveBomAsync(dto, true); TempData["SuccessMessage"] = "BOM 明細新增成功。"; return RedirectToAction(nameof(Index), new { productCode = dto.ProductCode }); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [HttpGet]
    [Authorize(Policy = "BOM.Manage")]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            // 以目前產品清單逐筆查詢 BOM，確保使用 API 已提供的讀取端點。
            var products = await _service.GetProductsAsync();
            foreach (var product in products)
            {
                var row = (await _service.GetBomAsync(product.ProductCode)).FirstOrDefault(x => x.Id == id);
                if (row != null)
                {
                    await LoadOptions();
                    return View(new ProductMaterialEditDto { Id = row.Id, ProductCode = row.ProductCode, MaterialCode = row.MaterialCode, RequiredQuantity = row.RequiredQuantity });
                }
            }
            return NotFound();
        }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; return RedirectToAction(nameof(Index)); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "BOM.Manage")]
    public async Task<IActionResult> Edit(int id, ProductMaterialEditDto dto)
    {
        dto.Id = id;
        await LoadOptions();
        if (!ModelState.IsValid) return View(dto);
        try { await _service.SaveBomAsync(dto, false); TempData["SuccessMessage"] = "BOM 明細修改成功。"; return RedirectToAction(nameof(Index), new { productCode = dto.ProductCode }); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(dto); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "BOM.Manage")]
    public async Task<IActionResult> Delete(int id, string productCode)
    {
        try { await _service.DeleteBomAsync(id); TempData["SuccessMessage"] = "BOM 明細已刪除。"; }
        catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
        return RedirectToAction(nameof(Index), new { productCode });
    }

    private async Task LoadOptions()
    {
        ViewBag.Products = await _service.GetProductsAsync();
        ViewBag.Materials = (await _service.GetMaterialsAsync()).Where(x => x.IsActive).ToList();
    }
}
