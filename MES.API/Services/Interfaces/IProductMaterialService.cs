using MES.API.Models;

namespace MES.API.Services.Interfaces
{
    public interface IProductMaterialService
    {
        Task<List<ProductMaterial>> GetByProductCodeAsync(string productCode);
        Task<ProductMaterial?> GetByIdAsync(int id);
        Task<ProductMaterial> CreateAsync(ProductMaterial item);
        Task<ProductMaterial?> UpdateAsync(int id, ProductMaterial item);
        Task<bool> DeleteAsync(int id);
    }
}
