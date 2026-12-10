using System.Linq;
namespace MES.Web.ViewModels
{
    public class DashboardViewModel
    {
        // 今日生產數量
        public int TodayProduction { get; set; }

        // 今日完工數量
        public int TodayCompleted { get; set; }

        // 待處理工單數量
        public int PendingOrders { get; set; }

        // 品質異常數量
        public int QualityIssues { get; set; }

        // 今日不良品數量
        public int DefectQuantity { get; set; }

        // 最近七日生產趨勢資料
        public List<DailyProductionViewModel> WeeklyProduction { get; set; }
            = new List<DailyProductionViewModel>();

        // 最近七日總生產量
        public int WeeklyTotalProduction =>
            WeeklyProduction.Sum(x => x.ProductionQuantity);

        // 最近七日總完工量
        public int WeeklyTotalCompleted =>
            WeeklyProduction.Sum(x => x.CompletedQuantity);

        // 最近七日未完工量
        public int WeeklyPendingQuantity =>
            WeeklyTotalProduction - WeeklyTotalCompleted;

        // 最近七日整體完工率
        public double WeeklyCompletionRate =>
            WeeklyTotalProduction > 0
                ? (double)WeeklyTotalCompleted / WeeklyTotalProduction * 100
                : 0;

        // 七日生產效率狀態
        public string WeeklyProductionStatus =>
            WeeklyCompletionRate >= 95
                ? "生產效率良好"
                : WeeklyCompletionRate >= 85
                    ? "生產效率普通"
                    : "生產效率偏低";
    }
}
