
using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MES.API.Repositories
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly MESDbContext _context;

        public MaterialRepository(MESDbContext context)
        {
            _context = context;
        }

        // 查詢全部物料
        public async Task<List<Material>> GetAllAsync()
        {
            return await _context.Materials
                .AsNoTracking()
                .OrderBy(x => x.MaterialCode)
                .ToListAsync();
        }

        // 依物料編號查詢
        public async Task<Material?> GetByCodeAsync(string materialCode)
        {
            return await _context.Materials
                .FirstOrDefaultAsync(
                    x => x.MaterialCode == materialCode);
        }

        // 新增物料
        public async Task AddAsync(Material material)
        {
            await _context.Materials.AddAsync(material);
        }

        // 更新物料
        public void Update(Material material)
        {
            _context.Materials.Update(material);
        }

        // 儲存變更
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
