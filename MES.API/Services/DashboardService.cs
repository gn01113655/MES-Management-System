
using MES.API.DTOs;
using MES.API.Repositories.Interfaces;
using MES.API.Services.Interfaces;

namespace MES.API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IProductionRepository _productionRepository;

        public DashboardService(
            IProductionRepository productionRepository)
        {
            _productionRepository = productionRepository;
        }

        // 查詢首頁儀表板統計資料
        public async Task<DashboardSummaryDto> GetDashboardSummary()
        {
            // 取得今天日期
            var today = DateTime.Today;

            // 今天的結束時間（不包含明天）
            var tomorrow = today.AddDays(1);

            // 近七日開始日期（包含今天）
            var weeklyStartDate = today.AddDays(-6);

            // 查詢今日生產數量
            var todayProduction =
                await _productionRepository.GetProductionQuantityByDateRange(
                    today, tomorrow);

            // 查詢今日完工數量
            var todayCompleted =
                await _productionRepository.GetCompletedQuantityByDateRange(
                    today, tomorrow);

            // 查詢全部生產數量
            var totalProduction =
                await _productionRepository.GetTotalProductionQuantity();

            // 查詢全部完工數量
            var totalCompleted =
                await _productionRepository.GetTotalCompletedQuantity();

            // 計算待完工數量
            var pendingQuantity = totalProduction - totalCompleted;

            // 查詢待完工報工筆數
            var pendingOrders =
                await _productionRepository.GetPendingProductionReportCount();

            // 計算完工率
            var completionRate = totalProduction > 0
                ? (double)totalCompleted / totalProduction * 100
                : 0;

            // 查詢近七日生產統計
            var weeklyProduction =
                await _productionRepository.GetDailyProductionSummary(
                    weeklyStartDate, tomorrow);

            // 整理 Dashboard 回傳資料
            return new DashboardSummaryDto
            {
                TodayProduction = todayProduction,
                TodayCompleted = todayCompleted,
                PendingQuantity = pendingQuantity,
                PendingOrders = pendingOrders,
                TotalProduction = totalProduction,
                TotalCompleted = totalCompleted,
                CompletionRate = Math.Round(completionRate, 2),
                WeeklyProduction = weeklyProduction
            };
        }
    }
}
