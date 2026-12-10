
namespace MES.API.DTOs
{
    public class ProductionCompletionResponseDto
    {
        // 完工紀錄編號
        public int Id { get; set; }

        // 對應的生產報工編號
        public int ProductionReportId { get; set; }

        // 完工日期
        public DateTime CompletionDate { get; set; }

        // 完工數量
        public int CompletedQuantity { get; set; }
    }
}
