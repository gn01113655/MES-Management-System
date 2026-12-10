
using Microsoft.EntityFrameworkCore;
using MES.API.Data;
using MES.API.Models;
using MES.API.Repositories.Interfaces;

namespace MES.API.Repositories
{
    public class ProductionRepository : IProductionRepository
    {
        private readonly MESDbContext _context;

        public ProductionRepository(MESDbContext context)
        {
            _context = context;
        }

        // 新增生產報工
        public async Task<ProductionReport> CreateProductionReport(
            ProductionReport productionReport)
        {
            await _context.ProductionReports.AddAsync(productionReport);

            await _context.SaveChangesAsync();

            return productionReport;
        }

        // 查詢單筆生產報工
        public async Task<ProductionReport?> GetProductionReportById(int id)
        {
            return await _context.ProductionReports
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // 查詢所有生產報工
        public async Task<List<ProductionReport>> GetAllProductionReports()
        {
            return await _context.ProductionReports
                .OrderByDescending(x => x.ReportDate)
                .ToListAsync();
        }

        // 新增完工紀錄
        public async Task<ProductionCompletion> CreateProductionCompletion(
            ProductionCompletion completion)
        {
            await _context.ProductionCompletions.AddAsync(completion);

            await _context.SaveChangesAsync();

            return completion;
        }

        // 查詢指定報工的完工紀錄
        public async Task<List<ProductionCompletion>> GetCompletionsByReportId(
            int productionReportId)
        {
            return await _context.ProductionCompletions
                .Where(x => x.ProductionReportId == productionReportId)
                .OrderBy(x => x.CompletionDate)
                .ToListAsync();
        }

        // 計算指定報工的累計完工數量
        public async Task<int> GetTotalCompletedQuantity(
            int productionReportId)
        {
            return await _context.ProductionCompletions
                .Where(x => x.ProductionReportId == productionReportId)
                .SumAsync(x => (int?)x.CompletedQuantity) ?? 0;
        }


        // 計算指定日期區間的生產總數
        public async Task<int> GetProductionQuantityByDateRange(
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.ProductionReports
                .Where(x => x.ReportDate >= startDate
                         && x.ReportDate < endDate)
                .SumAsync(x => (int?)x.ProductionQuantity) ?? 0;
        }

        // 計算指定日期區間的完工總數
        public async Task<int> GetCompletedQuantityByDateRange(
            DateTime startDate,
            DateTime endDate)
        {
            return await _context.ProductionCompletions
                .Where(x => x.CompletionDate >= startDate
                         && x.CompletionDate < endDate)
                .SumAsync(x => (int?)x.CompletedQuantity) ?? 0;
        }


        // 計算全部報工總數
        public async Task<int> GetTotalProductionQuantity()
        {
            return await _context.ProductionReports
                .SumAsync(x => (int?)x.ProductionQuantity) ?? 0;
        }

        // 計算全部完工總數
        public async Task<int> GetTotalCompletedQuantity()
        {
            return await _context.ProductionCompletions
                .SumAsync(x => (int?)x.CompletedQuantity) ?? 0;
        }


        // 計算尚未完工的報工筆數
        public async Task<int> GetPendingProductionReportCount()
        {
            var result =
                from report in _context.ProductionReports
                join completion in _context.ProductionCompletions
                    on report.Id equals completion.ProductionReportId
                    into completionGroup
                let completedQuantity =
                    completionGroup.Sum(x => (int?)x.CompletedQuantity) ?? 0
                where completedQuantity < report.ProductionQuantity
                select report.Id;

            return await result.CountAsync();
        }


        // 儲存資料庫變更
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        // 查詢每日生產統計
        public async Task<List<DailyProductionSummary>> GetDailyProductionSummary(
            DateTime startDate,
            DateTime endDate)
        {
            // 查詢每日報工數量
            var productionData = await _context.ProductionReports
                .Where(x => x.ReportDate >= startDate
                         && x.ReportDate < endDate)
                .GroupBy(x => x.ReportDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Quantity = g.Sum(x => x.ProductionQuantity)
                })
                .ToListAsync();

            // 查詢每日完工數量
            var completionData = await _context.ProductionCompletions
                .Where(x => x.CompletionDate >= startDate
                         && x.CompletionDate < endDate)
                .GroupBy(x => x.CompletionDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Quantity = g.Sum(x => x.CompletedQuantity)
                })
                .ToListAsync();

            // 整合每日資料
            var result = new List<DailyProductionSummary>();

            for (var date = startDate.Date;
                 date < endDate.Date;
                 date = date.AddDays(1))
            {
                var production = productionData
                    .FirstOrDefault(x => x.Date == date);

                var completion = completionData
                    .FirstOrDefault(x => x.Date == date);

                result.Add(new DailyProductionSummary
                {
                    Date = date,
                    ProductionQuantity = production?.Quantity ?? 0,
                    CompletedQuantity = completion?.Quantity ?? 0
                });
            }

            return result;
        }

    }
}
