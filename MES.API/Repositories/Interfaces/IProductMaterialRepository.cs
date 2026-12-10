using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IProductMaterialRepository
    {
        Task<List<ProductMaterial>> GetByProductCodeAsync(string productCode);
        Task<ProductMaterial?> GetByIdAsync(int id);
        Task<bool> ProductExistsAsync(string productCode);
        Task<bool> ActiveMaterialExistsAsync(string materialCode);
        Task<bool> ExistsAsync(string productCode, string materialCode, int? excludeId = null);
        Task AddAsync(ProductMaterial item);
        void Update(ProductMaterial item);
        void Remove(ProductMaterial item);
        Task SaveChangesAsync();
    }
}
