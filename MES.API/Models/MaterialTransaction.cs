
using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class MaterialTransaction
    {
        // 異動紀錄編號
        [Key]
        public int Id { get; set; }

        // 物料編號
        [Required]
        public string MaterialCode { get; set; } = null!;

        // 異動類型：IN、OUT、ADJUST
        [Required]
        [MaxLength(20)]
        public string TransactionType { get; set; } = null!;

        // 異動數量
        public decimal Quantity { get; set; }

        // 異動時間
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // 備註
        [MaxLength(200)]
        public string? Remark { get; set; }

        // 關聯工單編號（一般入庫/出庫可為 null）
        [MaxLength(30)]
        public string? WorkOrderNo { get; set; }

        // 物料關聯
        public Material Material { get; set; } = null!;
    }
}
