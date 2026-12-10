
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;

namespace MES.API.Services
{
    public class MaterialService : IMaterialService
    {
        private readonly IMaterialRepository _repository;

        public MaterialService(IMaterialRepository repository)
        {
            _repository = repository;
        }

        // 查詢全部物料
        public async Task<List<Material>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // 查詢單筆物料
        public async Task<Material?> GetByCodeAsync(string materialCode)
        {
            return await _repository.GetByCodeAsync(materialCode);
        }

        // 新增物料
        public async Task<Material> CreateAsync(Material material)
        {
            ValidateMaterial(material);

            var existingMaterial =
                await _repository.GetByCodeAsync(material.MaterialCode);

            if (existingMaterial != null)
            {
                throw new InvalidOperationException(
                    "此物料編號已經存在。");
            }

            material.MaterialCode = material.MaterialCode.Trim();
            material.MaterialName = material.MaterialName.Trim();
            material.Unit = material.Unit.Trim();
            material.MaterialType = material.MaterialType.Trim();

            if (material.Specification != null)
            {
                material.Specification = material.Specification.Trim();
            }

            material.IsActive = true;
            material.CreatedAt = DateTime.Now;

            await _repository.AddAsync(material);
            await _repository.SaveChangesAsync();

            return material;
        }

        // 修改物料
        public async Task<Material?> UpdateAsync(
            string materialCode,
            Material material)
        {
            var existingMaterial =
                await _repository.GetByCodeAsync(materialCode);

            if (existingMaterial == null)
            {
                return null;
            }

            ValidateMaterial(material);

            existingMaterial.MaterialName =
                material.MaterialName.Trim();

            existingMaterial.Specification =
                material.Specification?.Trim();

            existingMaterial.Unit =
                material.Unit.Trim();

            existingMaterial.MaterialType =
                material.MaterialType.Trim();

            existingMaterial.IsActive = material.IsActive;

            _repository.Update(existingMaterial);
            await _repository.SaveChangesAsync();

            return existingMaterial;
        }

        // 停用物料
        public async Task<bool> DeactivateAsync(string materialCode)
        {
            var material =
                await _repository.GetByCodeAsync(materialCode);

            if (material == null)
            {
                return false;
            }

            material.IsActive = false;

            _repository.Update(material);
            await _repository.SaveChangesAsync();

            return true;
        }

        // 驗證物料資料
        private static void ValidateMaterial(Material material)
        {
            if (material == null)
            {
                throw new ArgumentNullException(nameof(material));
            }

            if (string.IsNullOrWhiteSpace(material.MaterialCode))
            {
                throw new ArgumentException("物料編號不可空白。");
            }

            if (string.IsNullOrWhiteSpace(material.MaterialName))
            {
                throw new ArgumentException("物料名稱不可空白。");
            }

            if (string.IsNullOrWhiteSpace(material.Unit))
            {
                throw new ArgumentException("物料單位不可空白。");
            }

            if (string.IsNullOrWhiteSpace(material.MaterialType))
            {
                throw new ArgumentException("物料類型不可空白。");
            }
        }
    }
}
