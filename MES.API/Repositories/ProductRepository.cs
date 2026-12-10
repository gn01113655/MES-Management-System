using Microsoft.EntityFrameworkCore;
using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.DTOs;

namespace MES.API.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly MESDbContext _context;

        public ProductRepository(MESDbContext context)
        {
            _context = context;
        }
        // 查詢所有產品
        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products
                .AsNoTracking()
                .ToListAsync();
        }

        // 查詢特定編號產品
        public async Task<Product?> GetProductById(string id)
        {
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductCode == id);
        }

        // 扣庫存：保留追蹤
        public async Task<Product?> GetProductForUpdate(string productCode)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.ProductCode == productCode);
        }

        // 查詢低庫存
        public async Task<List<Product>> GetLowStockProducts()
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.StockQuantity < 100)
                .OrderBy(p => p.StockQuantity)
                .ToListAsync();
        }
        //新增產品
        public async Task<Product> CreateProduct(Product product)
        {
            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }
        //檢查產品編號是否已存在
        public async Task<bool> ExistsByProductCode(string productCode)
        {
            var exists = await _context.Products
                .AnyAsync(p => p.ProductCode == productCode);

            return exists;
        }

        // 更新產品
        public async Task<Product?> UpdateProduct(string id, Product product)
        {
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductCode == id);

            if (existingProduct == null)
            {
                return null;
            }

            // 設定原始 RowVersion，進行併發檢查
            _context.Entry(existingProduct)
                .Property(p => p.RowVersion)
                .OriginalValue = product.RowVersion;

            existingProduct.ProductName = product.ProductName;
            existingProduct.StockQuantity = product.StockQuantity;

            await _context.SaveChangesAsync();

            return existingProduct;
        }

        //移除產品
        public async Task<bool> DeleteProduct(string id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductCode == id);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }
        //彙總
        public async Task<List<ProductStockSummaryDto>> GetStockGroupSummary()
        {
            var result = await _context.Products
                .GroupBy(p => p.StockQuantity < 100)
                //使用ProductStockSummaryDto 型別
                .Select(group => new ProductStockSummaryDto
                {
                    IsLowStock = group.Key,
                    ProductCount = group.Count(),
                    TotalStock = group.Sum(p => p.StockQuantity),
                    AverageStock = group.Average(p => p.StockQuantity)
                })
                .ToListAsync();

            return result;
        }
        //庫存出庫
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        //分群彙總
        public async Task<List<ProductInventorySummaryDto>>
    GetInventorySummary()
        {
            var result = await _context.Products
                .Select(p => new ProductInventorySummaryDto
                {
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CurrentStock = p.StockQuantity,

                    TotalInbound = _context.StockTransactions
                        .Where(t => t.ProductCode == p.ProductCode &&
                                    t.TransactionType == "IN")
                        .Select(t => (int?)t.Quantity)
                        .Sum() ?? 0,

                    TotalOutbound = _context.StockTransactions
                        .Where(t => t.ProductCode == p.ProductCode &&
                                    t.TransactionType == "OUT")
                        .Select(t => (int?)t.Quantity)
                        .Sum() ?? 0
                })
                .ToListAsync();

            return result;
        }
    }
}