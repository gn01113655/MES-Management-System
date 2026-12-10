
namespace MES.API.DTOs
{
    public class ProductionReportResponseDto
    {
        // 報工紀錄編號
        public int Id { get; set; }

        // 產品編號
        public string ProductCode { get; set; }

        // 報工日期
        public DateTime ReportDate { get; set; }

        // 生產數量
        public int ProductionQuantity { get; set; }
    }
}
