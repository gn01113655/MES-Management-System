
using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class ProductionReportCreateDto
    {
        // 產品編號
        [Required]
        public string ProductCode { get; set; }

        // 報工日期
        [Required]
        public DateTime ReportDate { get; set; }

        // 生產數量
        [Range(1, 1000000)]
        public int ProductionQuantity { get; set; }
    }
}
