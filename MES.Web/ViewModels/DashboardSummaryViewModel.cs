namespace MES.Web.ViewModels
{
    public class DashboardSummaryViewModel
    {
        public int TodayProduction { get; set; }

        public int TodayCompleted { get; set; }

        public int PendingQuantity { get; set; }

        public int PendingOrders { get; set; }

        public int TotalProduction { get; set; }

        public int TotalCompleted { get; set; }

        public double CompletionRate { get; set; }

        public List<DailyProductionViewModel> WeeklyProduction
        { get; set; } = new List<DailyProductionViewModel>();
    }
}