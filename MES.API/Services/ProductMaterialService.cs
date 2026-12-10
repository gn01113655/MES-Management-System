using MES.API.Exceptions;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;

namespace MES.API.Services
{
    public class ProductMaterialService : IProductMaterialService
    {
        private readonly IProductMaterialRepository _repository;

        public ProductMaterialService(IProductMaterialRepository repository) =>
            _repository = repository;

        public Task<List<ProductMaterial>> GetByProductCodeAsync(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
                throw new BusinessException("產品編號不可空白。", 400);

            return _repository.GetByProductCodeAsync(productCode.Trim());
        }

        public Task<ProductMaterial?> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new BusinessException("BOM ID 必須大於 0。", 400);

            return _repository.GetByIdAsync(id);
        }

        public async Task<ProductMaterial> CreateAsync(ProductMaterial item)
        {
            Validate(item);
            item.ProductCode = item.ProductCode.Trim();
            item.MaterialCode = item.MaterialCode.Trim();

            if (!await _repository.ProductExistsAsync(item.ProductCode))
                throw new BusinessException("找不到指定的產品。", 404);

            if (!await _repository.ActiveMaterialExistsAsync(item.MaterialCode))
                throw new BusinessException("物料不存在或已停用。", 404);

            if (await _repository.ExistsAsync(item.ProductCode, item.MaterialCode))
                throw new BusinessException("此產品 BOM 已存在相同物料。", 409);

            await _repository.AddAsync(item);
            await _repository.SaveChangesAsync();
            return item;
        }

        public async Task<ProductMaterial?> UpdateAsync(int id, ProductMaterial item)
        {
            Validate(item);
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            var productCode = item.ProductCode.Trim();
            var materialCode = item.MaterialCode.Trim();

            if (!await _repository.ProductExistsAsync(productCode))
                throw new BusinessException("找不到指定的產品。", 404);

            if (!await _repository.ActiveMaterialExistsAsync(materialCode))
                throw new BusinessException("物料不存在或已停用。", 404);

            if (await _repository.ExistsAsync(productCode, materialCode, id))
                throw new BusinessException("此產品 BOM 已存在相同物料。", 409);

            existing.ProductCode = productCode;
            existing.MaterialCode = materialCode;
            existing.RequiredQuantity = item.RequiredQuantity;

            _repository.Update(existing);
            await _repository.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            _repository.Remove(existing);
            await _repository.SaveChangesAsync();
            return true;
        }

        private static void Validate(ProductMaterial item)
        {
            if (item == null)
                throw new BusinessException("BOM 資料不可為空。", 400);
            if (string.IsNullOrWhiteSpace(item.ProductCode))
                throw new BusinessException("產品編號不可空白。", 400);
            if (string.IsNullOrWhiteSpace(item.MaterialCode))
                throw new BusinessException("物料編號不可空白。", 400);
            if (item.RequiredQuantity <= 0)
                throw new BusinessException("BOM 單位用量必須大於 0。", 400);
        }
    }
}
