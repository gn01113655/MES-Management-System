using MES.API.Models;
using MES.API.DTOs;

namespace MES.API.Services.Interfaces
{
    public interface IProductService
    {
        //查詢最低庫存介面方法
        Task<List<Product>> GetLowStockProducts();
        //查詢所有產品介面方法
        Task<List<Product>> GetAllProducts();
        //查詢特定編號產品
        Task<Product?> GetProductById(string id);
        // 新增商品
        Task<Product> CreateProduct(Product product);
        // 修改商品
        Task<Product?> UpdateProduct(string id, Product product);
        // 刪除商品
        Task<bool> DeleteProduct(string id);
        // 商品庫存分組統計
        Task<List<ProductStockSummaryDto>> GetStockGroupSummary();
        Task<Product> IssueProduct(string productCode, int issueQuantity, string idempotencyKey);
        //庫存彙總
        Task<List<ProductInventorySummaryDto>> GetInventorySummary();
        //入庫產品
        Task<Product> ReceiveProduct(string productCode, int receiptQuantity);
    }
}