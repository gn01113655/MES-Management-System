
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;

namespace MES.API.Services
{
    public class StockTransactionService
        : IStockTransactionService
    {
        private readonly IStockTransactionRepository
            _repository;

        public StockTransactionService(
            IStockTransactionRepository repository)
        {
            _repository = repository;
        }

        // 新增庫存異動紀錄
        public Task<StockTransaction> CreateTransaction(
            StockTransaction transaction)
        {
            _repository.AddTransaction(transaction);

            return Task.FromResult(transaction);
        }

        // 查詢產品庫存異動紀錄
        public async Task<List<StockTransaction>>
            GetTransactionsByProductCode(string productCode)
        {
            var result = await _repository
                .GetTransactionsByProductCode(productCode);

            return result;
        }

        // 查詢全部庫存異動紀錄
        public async Task<List<StockTransaction>>
            GetAllTransactions()
        {
            var result = await _repository.GetAllTransactions();

            return result;
        }
    }
}
