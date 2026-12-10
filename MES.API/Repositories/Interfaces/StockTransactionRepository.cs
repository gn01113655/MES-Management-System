
using Microsoft.EntityFrameworkCore;
using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;

namespace MES.API.Repositories
{
    public class StockTransactionRepository
        : IStockTransactionRepository
    {
        private readonly MESDbContext _context;

        public StockTransactionRepository(MESDbContext context)
        {
            _context = context;
        }

        // 新增庫存異動紀錄
        public void AddTransaction(StockTransaction transaction)
        {
            _context.StockTransactions.Add(transaction);
        }

        // 查詢產品的庫存異動紀錄
        public async Task<List<StockTransaction>>
            GetTransactionsByProductCode(string productCode)
        {
            var transactions = await _context.StockTransactions
                .Where(t => t.ProductCode == productCode)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            return transactions;
        }

        // 查詢全部庫存異動紀錄
        public async Task<List<StockTransaction>> GetAllTransactions()
        {
            var transactions = await _context.StockTransactions
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();

            return transactions;
        }

    }


}
