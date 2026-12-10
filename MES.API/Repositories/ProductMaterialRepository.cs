using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Repositories
{
    public class ProductMaterialRepository : IProductMaterialRepository
    {
        private readonly MESDbContext _context;

        public ProductMaterialRepository(MESDbContext context) => _context = context;

        public Task<List<ProductMaterial>> GetByProductCodeAsync(string productCode) =>
            _context.ProductMaterials.AsNoTracking()
                .Include(x => x.Material)
                .Where(x => x.ProductCode == productCode)
                .OrderBy(x => x.MaterialCode)
                .ToListAsync();

        public Task<ProductMaterial?> GetByIdAsync(int id) =>
            _context.ProductMaterials.FirstOrDefaultAsync(x => x.Id == id);

        public Task<bool> ProductExistsAsync(string productCode) =>
            _context.Products.AnyAsync(x => x.ProductCode == productCode);

        public Task<bool> ActiveMaterialExistsAsync(string materialCode) =>
            _context.Materials.AnyAsync(x =>
                x.MaterialCode == materialCode && x.IsActive);

        public Task<bool> ExistsAsync(
            string productCode, string materialCode, int? excludeId = null)
        {
            var query = _context.ProductMaterials.Where(x =>
                x.ProductCode == productCode && x.MaterialCode == materialCode);

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync();
        }

        public Task AddAsync(ProductMaterial item) =>
            _context.ProductMaterials.AddAsync(item).AsTask();

        public void Update(ProductMaterial item) =>
            _context.ProductMaterials.Update(item);

        public void Remove(ProductMaterial item) =>
            _context.ProductMaterials.Remove(item);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
