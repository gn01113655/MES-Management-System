using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Repositories
{
    public class MaterialStockRepository : IMaterialStockRepository
    {
        private readonly MESDbContext _context;

        public MaterialStockRepository(MESDbContext context) => _context = context;

        public Task<List<MaterialStock>> GetAllAsync() =>
            _context.MaterialStocks.AsNoTracking()
                .Include(x => x.Material)
                .OrderBy(x => x.MaterialCode)
                .ToListAsync();

        public Task<MaterialStock?> GetByMaterialCodeAsync(string materialCode) =>
            _context.MaterialStocks.AsNoTracking()
                .Include(x => x.Material)
                .FirstOrDefaultAsync(x => x.MaterialCode == materialCode);

        public Task<List<MaterialStock>> GetLowStockAsync() =>
            _context.MaterialStocks.AsNoTracking()
                .Include(x => x.Material)
                .Where(x => x.Quantity <= x.SafetyStock)
                .OrderBy(x => x.Quantity - x.SafetyStock)
                .ToListAsync();

        public Task<MaterialStock?> GetTrackedByMaterialCodeAsync(string materialCode) =>
            _context.MaterialStocks
                .FirstOrDefaultAsync(x => x.MaterialCode == materialCode);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
