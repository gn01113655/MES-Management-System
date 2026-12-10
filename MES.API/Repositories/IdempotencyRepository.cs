
using Microsoft.EntityFrameworkCore;
using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;

namespace MES.API.Repositories
{
    public class IdempotencyRepository : IIdempotencyRepository
    {
        private readonly MESDbContext _context;

        public IdempotencyRepository(MESDbContext context)
        {
            _context = context;
        }

        // 檢查指定的 Key 是否已經存在
        public async Task<bool> ExistsByKey(string key)
        {
            return await _context.IdempotencyRecords
                .AnyAsync(x => x.Key == key);
        }

        // 根據 Key 取得完整的冪等性紀錄
        public async Task<IdempotencyRecord?> GetByKey(string key)
        {
            return await _context.IdempotencyRecords
                .FirstOrDefaultAsync(x => x.Key == key);
        }

        // 新增一筆冪等性紀錄
        public void AddRecord(IdempotencyRecord record)
        {
            _context.IdempotencyRecords.Add(record);
        }
    }
}
