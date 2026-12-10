using MES.API.DTOs;
using MES.API.Models;
using MES.API.Repositories;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using MES.API.Exceptions;
using System.Text.Json;
using MES.API.Data;

namespace MES.API.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IStockTransactionRepository _stockTransactionRepository;
        private readonly IIdempotencyRepository _idempotencyRepository;
        private readonly MESDbContext _context;

        //====增加 IProductRepository介面方法(建構子)
        public ProductService(IProductRepository productRepository  
            ,IStockTransactionRepository stockTransactionRepository,
            IIdempotencyRepository idempotencyRepository,
             MESDbContext context)
        {
            _productRepository = productRepository;
            _stockTransactionRepository = stockTransactionRepository;
            _idempotencyRepository = idempotencyRepository;
            _context = context;
        }

        //查詢低於100的商品
        public async Task<List<Product>> GetLowStockProducts()
        {
            var products = await _productRepository.GetLowStockProducts();  
            return products;
        }
        //查詢所有商品
        public async Task<List<Product>> GetAllProducts()
        {
            var products = await _productRepository.GetAllProducts();

            return products;
        }
        public async Task<Product?> GetProductById(string id)
        {
            System.Diagnostics.Debug.WriteLine("進入 GetProductById");

            var product = await _productRepository.GetProductById(id);

            System.Diagnostics.Debug.WriteLine("查詢完成");

            return product;
        }
        // 新增商品
        public async Task<Product> CreateProduct(Product product)
        {
            //檢查產品是否已存在
            var exists = await _productRepository.ExistsByProductCode(product.ProductCode);
            // 如果已存在，就拒絕新增
            if (exists)
            {
                throw new Exception("產品編號已經存在，無法新增！");
            }
            //若不存在則新增
            var result = await _productRepository.CreateProduct(product);
            return result;
        }

        // 修改商品
        public async Task<Product?> UpdateProduct(string id, Product product)
        {
            try
            {
                var result = await _productRepository.UpdateProduct(id, product);
                return result;
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new BusinessException(
                    "產品資料已被其他使用者修改，請重新讀取最新資料後再更新！",
                    409);
            }
        }

        // 刪除商品
        public async Task<bool> DeleteProduct(string id)
        {
            var result = await _productRepository.DeleteProduct(id);

            return result;
        }

        // 商品庫存分組統計
        public async Task<List<ProductStockSummaryDto>> GetStockGroupSummary()
        {
            var result = await _productRepository.GetStockGroupSummary();

            return result;
        }



        // 出貨扣庫存
        public async Task<Product> IssueProduct(
            string productCode,
            int issueQuantity,
            string idempotencyKey)
        {
            // 0. 檢查出庫數量
            if (issueQuantity <= 0)
            {
                throw new BusinessException(
                    "出庫數量必須大於 0！",
                    400);
            }

            // 1. 檢查 Idempotency Key 是否已經使用過
            var existingRecord = await _idempotencyRepository
                .GetByKey(idempotencyKey);

            if (existingRecord != null)
            {
                if (existingRecord.ProductCode != productCode ||
                    existingRecord.IssueQuantity != issueQuantity)
                {
                    throw new BusinessException(
                        "相同的 Idempotency Key 不可用於不同的出庫內容！",
                        409);
                }

                var savedProduct = JsonSerializer.Deserialize<Product>(
                    existingRecord.ResponseData);

                if (savedProduct == null)
                {
                    throw new InvalidOperationException(
                        "冪等性紀錄中的回應資料無法解析。");
                }

                return savedProduct;
            }

            // 2. 開始資料庫交易
            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 3. 查詢產品
                var product = await _productRepository
                    .GetProductForUpdate(productCode);

                // 4. 檢查產品是否存在
                if (product == null)
                {
                    throw new BusinessException(
                        "產品不存在，無法出庫！", 404);
                }

                // 5. 檢查庫存是否足夠
                if (product.StockQuantity < issueQuantity)
                {
                    throw new BusinessException(
                        "庫存不足，無法出庫！", 409);
                }

                // 6. 扣除庫存
                product.StockQuantity -= issueQuantity;

                // 7. 建立 OUT 出庫紀錄
                var stockTransaction = new StockTransaction
                {
                    ProductCode = productCode,
                    TransactionType = "OUT",
                    Quantity = issueQuantity,
                    TransactionDate = DateTime.Now
                };

                _stockTransactionRepository.AddTransaction(
                    stockTransaction);

                // 8. 第一次儲存
                // 儲存庫存與 OUT 紀錄，取得最新 RowVersion
                await _productRepository.SaveChangesAsync();

                // 9. 建立冪等性紀錄
                // 此時 product 已經取得最新 RowVersion
                var idempotencyRecord = new IdempotencyRecord
                {
                    Key = idempotencyKey,
                    ProductCode = productCode,
                    IssueQuantity = issueQuantity,
                    ResponseData = JsonSerializer.Serialize(product),
                    CreatedAt = DateTime.Now
                };

                _idempotencyRepository.AddRecord(idempotencyRecord);

                // 10. 第二次儲存
                await _productRepository.SaveChangesAsync();

                // 11. 提交資料庫交易
                await dbTransaction.CommitAsync();

                return product;
            }
            catch (DbUpdateConcurrencyException)
            {
                // 12. 發生併發衝突，先回復交易
                await dbTransaction.RollbackAsync();

                // 確認是否其實是相同請求已經成功
                var savedProduct = await GetIdempotentResult(
                    idempotencyKey,
                    productCode,
                    issueQuantity);

                if (savedProduct != null)
                {
                    return savedProduct;
                }

                throw;
            }
            catch (DbUpdateException ex) when (IsUniqueKeyViolation(ex))
            {
                // 13. 發生唯一索引衝突，先回復交易
                await dbTransaction.RollbackAsync();

                // 確認是否有相同請求先完成
                var savedProduct = await GetIdempotentResult(
                    idempotencyKey,
                    productCode,
                    issueQuantity);

                if (savedProduct != null)
                {
                    return savedProduct;
                }

                throw;
            }
            catch
            {
                // 14. 其他錯誤，一律回復交易
                await dbTransaction.RollbackAsync();

                throw;
            }
        }



        //庫存彙總
        public async Task<List<ProductInventorySummaryDto>> GetInventorySummary()
        {
            var result = await _productRepository.GetInventorySummary();

            return result;
        }

        // 入庫紀錄
        public async Task<Product> ReceiveProduct(
            string productCode,
            int receiptQuantity)
        {
            // 開始資料庫交易
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. 查詢產品
                var product = await _productRepository
                    .GetProductForUpdate(productCode);

                // 2. 確認產品存在
                if (product == null)
                    throw new BusinessException("產品不存在，無法入庫！", 404);

                // 3. 增加庫存
                product.StockQuantity += receiptQuantity;

                // 4. 建立入庫交易紀錄
                var stockTransaction = new StockTransaction
                {
                    ProductCode = productCode,
                    TransactionType = "IN",
                    Quantity = receiptQuantity,
                    TransactionDate = DateTime.Now
                };

                // 5. 新增交易紀錄
                _stockTransactionRepository.AddTransaction(stockTransaction);

                // 6. 儲存資料庫變更
                await _productRepository.SaveChangesAsync();

                // 7. 提交交易
                await transaction.CommitAsync();

                return product;
            }
            catch
            {
                // 發生錯誤，回復資料庫變更
                await transaction.RollbackAsync();

                throw;
            }
        }

        //私有方法
        private async Task<Product?> GetIdempotentResult(
        string idempotencyKey,
        string productCode,
        int issueQuantity)
        {
            // 清除目前 DbContext 追蹤的實體
            _context.ChangeTracker.Clear();

            // 重新從資料庫查詢已成功寫入的冪等性紀錄
            var existingRecord = await _idempotencyRepository.GetByKey(idempotencyKey);

            // 如果沒有紀錄，代表這次衝突不是由相同 Key 的請求造成
            if (existingRecord == null)
            {
                return null;
            }

            // 相同 Key 不允許搭配不同出庫內容
            if (existingRecord.ProductCode != productCode ||
                existingRecord.IssueQuantity != issueQuantity)
            {
                throw new BusinessException(
                    "相同的 Idempotency Key 不可用於不同的出庫內容！",
                    409);
            }

            // 還原先前儲存的回應資料
            var savedProduct = JsonSerializer.Deserialize<Product>(
                existingRecord.ResponseData);

            if (savedProduct == null)
            {
                throw new InvalidOperationException(
                    "冪等性紀錄中的回應資料無法解析。");
            }

            return savedProduct;
        }
        //違反時錯誤代碼
        private static bool IsUniqueKeyViolation(DbUpdateException ex)
        {
            return ex.GetBaseException()
                is Microsoft.Data.SqlClient.SqlException sqlException
                && (sqlException.Number == 2601 ||
                    sqlException.Number == 2627);
        }
    }
}