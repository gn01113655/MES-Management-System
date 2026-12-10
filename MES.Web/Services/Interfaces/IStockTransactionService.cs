
using MES.Web.Models;

namespace MES.Web.Services.Interfaces
{
    public interface IStockTransactionService
    {
        // 查詢全部庫存異動紀錄
        Task<List<StockTransactionDto>> GetAllTransactionsAsync();

        // 查詢指定產品的庫存異動紀錄
        Task<List<StockTransactionDto>> GetTransactionsByProductCodeAsync(
            string productCode);
    }
}
