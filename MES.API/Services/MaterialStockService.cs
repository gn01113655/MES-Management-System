using MES.API.Exceptions;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;

namespace MES.API.Services
{
    public class MaterialStockService : IMaterialStockService
    {
        private readonly IMaterialStockRepository _repository;

        public MaterialStockService(IMaterialStockRepository repository) =>
            _repository = repository;

        public Task<List<MaterialStock>> GetAllAsync() =>
            _repository.GetAllAsync();

        public Task<List<MaterialStock>> GetLowStockAsync() =>
            _repository.GetLowStockAsync();

        public Task<MaterialStock?> GetByMaterialCodeAsync(string materialCode)
        {
            if (string.IsNullOrWhiteSpace(materialCode))
                throw new BusinessException("物料編號不可空白。", 400);

            return _repository.GetByMaterialCodeAsync(materialCode.Trim());
        }

        public async Task<MaterialStock?> UpdateSafetyStockAsync(
            string materialCode, decimal safetyStock)
        {
            if (string.IsNullOrWhiteSpace(materialCode))
                throw new BusinessException("物料編號不可空白。", 400);
            if (safetyStock < 0)
                throw new BusinessException("安全庫存不可小於 0。", 400);

            var stock = await _repository.GetTrackedByMaterialCodeAsync(materialCode.Trim());
            if (stock == null) return null;

            stock.SafetyStock = safetyStock;
            stock.UpdatedAt = DateTime.Now;
            await _repository.SaveChangesAsync();
            return stock;
        }
    }
}
