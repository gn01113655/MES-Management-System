using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IMaterialTransactionRepository
    {
        Task<MaterialTransaction> CreateAndUpdateStockAsync(
            MaterialTransaction transaction);
        Task<List<MaterialTransaction>> GetByMaterialCodeAsync(string materialCode);
        Task<List<MaterialTransaction>> GetAllAsync();
    }
}
