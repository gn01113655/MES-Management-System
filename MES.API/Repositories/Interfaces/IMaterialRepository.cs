
using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IMaterialRepository
    {
        // 查詢全部物料
        Task<List<Material>> GetAllAsync();

        // 依物料編號查詢
        Task<Material?> GetByCodeAsync(string materialCode);

        // 新增物料
        Task AddAsync(Material material);

        // 更新物料
        void Update(Material material);

        // 儲存變更
        Task SaveChangesAsync();
    }
}
