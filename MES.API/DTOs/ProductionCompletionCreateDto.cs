
using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class ProductionCompletionCreateDto
    {
        // 對應的生產報工編號
        [Required]
        [Range(1, int.MaxValue)]
        public int ProductionReportId { get; set; }

        // 完工日期
        [Required]
        public DateTime CompletionDate { get; set; }

        // 完工數量
        [Range(1, 1000000)]
        public int CompletedQuantity { get; set; }
    }
}
