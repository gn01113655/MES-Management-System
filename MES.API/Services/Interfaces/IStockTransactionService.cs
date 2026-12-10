
using MES.API.Models;

namespace MES.API.Services.Interfaces
{
    public interface IStockTransactionService
    {
        // 新增庫存異動紀錄
        Task<StockTransaction> CreateTransaction(
            StockTransaction transaction);

        // 查詢產品庫存異動紀錄
        Task<List<StockTransaction>> GetTransactionsByProductCode(
            string productCode);

        // 查詢全部庫存異動紀錄
        Task<List<StockTransaction>> GetAllTransactions();
    }

}
