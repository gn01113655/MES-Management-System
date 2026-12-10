using System.Data;
using MES.API.Data;
using MES.API.Exceptions;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Repositories
{
    public class MaterialTransactionRepository : IMaterialTransactionRepository
    {
        private readonly MESDbContext _context;

        public MaterialTransactionRepository(MESDbContext context) =>
            _context = context;

        public async Task<MaterialTransaction> CreateAndUpdateStockAsync(
            MaterialTransaction transaction)
        {
            // Serializable 可避免兩個請求同時讀取舊庫存後互相覆蓋。
            // MaterialStocks.MaterialCode 已有唯一索引，供鎖定範圍查詢使用。
            await using var dbTransaction = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var materialExists = await _context.Materials.AnyAsync(x =>
                    x.MaterialCode == transaction.MaterialCode && x.IsActive);

                if (!materialExists)
                    throw new BusinessException("物料不存在或已停用。", 404);

                var stock = await _context.MaterialStocks
                    .FirstOrDefaultAsync(x =>
                        x.MaterialCode == transaction.MaterialCode);

                if (stock == null)
                {
                    stock = new MaterialStock
                    {
                        MaterialCode = transaction.MaterialCode,
                        Quantity = 0,
                        SafetyStock = 0,
                        UpdatedAt = DateTime.Now
                    };
                    await _context.MaterialStocks.AddAsync(stock);
                }

                decimal change = transaction.TransactionType switch
                {
                    "IN" => transaction.Quantity,
                    "OUT" => -transaction.Quantity,
                    "ADJUST" => transaction.Quantity,
                    _ => throw new BusinessException("異動類型必須是 IN、OUT 或 ADJUST。", 400)
                };

                var newQuantity = stock.Quantity + change;
                if (newQuantity < 0)
                    throw new BusinessException("庫存不足，不能執行此次異動。", 409);

                stock.Quantity = newQuantity;
                stock.UpdatedAt = DateTime.Now;

                transaction.TransactionDate = DateTime.Now;
                await _context.MaterialTransactions.AddAsync(transaction);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return transaction;
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        public Task<List<MaterialTransaction>> GetByMaterialCodeAsync(
            string materialCode) =>
            _context.MaterialTransactions.AsNoTracking()
                .Include(x => x.Material)
                .Where(x => x.MaterialCode == materialCode)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();

        public Task<List<MaterialTransaction>> GetAllAsync() =>
            _context.MaterialTransactions.AsNoTracking()
                .Include(x => x.Material)
                .OrderByDescending(x => x.TransactionDate)
                .ThenByDescending(x => x.Id)
                .ToListAsync();
    }
}
