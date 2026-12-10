using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IMaterialStockRepository
    {
        Task<List<MaterialStock>> GetAllAsync();
        Task<MaterialStock?> GetByMaterialCodeAsync(string materialCode);
        Task<List<MaterialStock>> GetLowStockAsync();
        Task<MaterialStock?> GetTrackedByMaterialCodeAsync(string materialCode);
        Task SaveChangesAsync();
    }
}
