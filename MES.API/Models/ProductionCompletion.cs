
using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class ProductionCompletion
    {
        // 完工紀錄編號
        [Key]
        public int Id { get; set; }

        // 對應的報工紀錄編號
        [Required]
        public int ProductionReportId { get; set; }

        // 完工日期
        public DateTime CompletionDate { get; set; }

        // 完工數量
        public int CompletedQuantity { get; set; }

        // 對應的生產報工紀錄
        public ProductionReport ProductionReport { get; set; } = null!;
    }
}
