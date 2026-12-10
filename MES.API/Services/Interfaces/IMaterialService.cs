
using MES.API.Models;

namespace MES.API.Services.Interfaces
{
    public interface IMaterialService
    {
        // 查詢全部物料
        Task<List<Material>> GetAllAsync();

        // 查詢單筆物料
        Task<Material?> GetByCodeAsync(string materialCode);

        // 新增物料
        Task<Material> CreateAsync(Material material);

        // 修改物料
        Task<Material?> UpdateAsync(
            string materialCode,
            Material material);

        // 停用物料
        Task<bool> DeactivateAsync(string materialCode);
    }
}
