using MES.API.DTOs;
using MES.API.Models;

namespace MES.API.Services.Interfaces
{
    public interface IMaterialTransactionService
    {
        Task<MaterialTransaction> CreateAsync(CreateMaterialTransactionRequest request);
        Task<List<MaterialTransaction>> GetByMaterialCodeAsync(string materialCode);
        Task<List<MaterialTransaction>> GetAllAsync();
    }
}
