
namespace MES.API.Models
{
    public class DailyProductionSummary
    {
        // 統計日期
        public DateTime Date { get; set; }

        // 當日生產數量
        public int ProductionQuantity { get; set; }

        // 當日完工數量
        public int CompletedQuantity { get; set; }
    }
}
