
using MES.API.Models;

namespace MES.API.Repositories.Interfaces
{
    public interface IProductionRepository
    {
        // 新增生產報工
        Task<ProductionReport> CreateProductionReport(
            ProductionReport productionReport);

        // 查詢單筆生產報工
        Task<ProductionReport?> GetProductionReportById(int id);

        // 查詢所有生產報工
        Task<List<ProductionReport>> GetAllProductionReports();

        // 新增完工紀錄
        Task<ProductionCompletion> CreateProductionCompletion(
            ProductionCompletion completion);

        // 查詢指定報工的完工紀錄
        Task<List<ProductionCompletion>> GetCompletionsByReportId(
            int productionReportId);

        // 計算指定報工的累計完工數量
        Task<int> GetTotalCompletedQuantity(
            int productionReportId);


        // 計算指定日期區間的生產總數
        Task<int> GetProductionQuantityByDateRange(
            DateTime startDate,
            DateTime endDate);

        // 計算指定日期區間的完工總數
        Task<int> GetCompletedQuantityByDateRange(
            DateTime startDate,
            DateTime endDate);

        // 計算全部報工總數
        Task<int> GetTotalProductionQuantity();

        // 計算全部完工總數
        Task<int> GetTotalCompletedQuantity();

        // 計算尚未完工的報工筆數
        Task<int> GetPendingProductionReportCount();

        // 查詢每日生產統計
        Task<List<DailyProductionSummary>> GetDailyProductionSummary(
            DateTime startDate,
            DateTime endDate);

        // 儲存資料庫變更
        Task SaveChangesAsync();
    }
}
