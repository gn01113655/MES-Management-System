using MES.API.DTOs;
using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    //建立介面
    public interface IProductRepository
    {
        //取得所有產品資料
        Task<List<Product>> GetAllProducts();

        //取得特定編號產品
        Task<Product?> GetProductById(string id);

        //更新庫存量
        Task<Product?> GetProductForUpdate(string productCode);

        //取得低庫存產品
        Task<List<Product>> GetLowStockProducts();

        //新增產品
        Task<Product> CreateProduct(Product product);

        //確認產品是否已存在
        Task<bool> ExistsByProductCode(string productCode);

        //更新產品
        Task<Product?> UpdateProduct(string id, Product product);

        //移除產品
        Task<bool> DeleteProduct(string id);

        //分組商品彙總
        Task<List<ProductStockSummaryDto>> GetStockGroupSummary();
        // 儲存資料庫變更
        Task SaveChangesAsync();

        //取得庫存彙總
        Task<List<ProductInventorySummaryDto>> GetInventorySummary();

    }
}