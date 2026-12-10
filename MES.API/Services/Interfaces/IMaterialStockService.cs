using MES.API.Models;

namespace MES.API.Services.Interfaces
{
    public interface IMaterialStockService
    {
        Task<List<MaterialStock>> GetAllAsync();
        Task<MaterialStock?> GetByMaterialCodeAsync(string materialCode);
        Task<List<MaterialStock>> GetLowStockAsync();
        Task<MaterialStock?> UpdateSafetyStockAsync(string materialCode, decimal safetyStock);
    }
}
