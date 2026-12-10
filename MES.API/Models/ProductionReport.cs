
using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class ProductionReport
    {
        // 報工紀錄編號
        [Key]
        public int Id { get; set; }

        // 產品編號
        [Required]
        public string ProductCode { get; set; } = null!;

        // 報工日期
        public DateTime ReportDate { get; set; }

        // 生產數量
        public int ProductionQuantity { get; set; }

        // 對應產品
        public Product Product { get; set; } = null!;
    }
}
