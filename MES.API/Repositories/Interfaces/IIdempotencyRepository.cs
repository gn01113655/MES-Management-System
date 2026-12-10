
using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IIdempotencyRepository
    {
        // 檢查指定的 Key 是否已存在
        Task<bool> ExistsByKey(string key);

        // 根據 Key 取得完整的冪等性紀錄
        Task<IdempotencyRecord?> GetByKey(string key);

        // 新增一筆冪等性紀錄
        void AddRecord(IdempotencyRecord record);
    }
}
