
using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IStockTransactionRepository
    {
        // 新增庫存異動紀錄
        /*  Task<StockTransaction> CreateTransaction(
              StockTransaction transaction);*/
        void AddTransaction(StockTransaction transaction);
        // 查詢產品的庫存異動紀錄
        Task<List<StockTransaction>> GetTransactionsByProductCode(
            string productCode);
        // 查詢全部庫存異動紀錄
        Task<List<StockTransaction>> GetAllTransactions();
    }
}
