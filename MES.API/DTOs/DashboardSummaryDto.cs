
using MES.API.Models;

namespace MES.API.DTOs
{
    public class DashboardSummaryDto
    {
        // 今日生產數量
        public int TodayProduction { get; set; }

        // 今日完工數量
        public int TodayCompleted { get; set; }

        // 待完工數量
        public int PendingQuantity { get; set; }

        // 待完工報工筆數
        public int PendingOrders { get; set; }

        // 全部生產數量
        public int TotalProduction { get; set; }

        // 全部完工數量
        public int TotalCompleted { get; set; }

        // 生產完成率
        public double CompletionRate { get; set; }

        // 近七日每日生產統計
        public List<DailyProductionSummary> WeeklyProduction { get; set; }
            = new List<DailyProductionSummary>();
    }
}
