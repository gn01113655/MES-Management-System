
using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class MaterialStock
    {
        // 庫存資料編號
        [Key]
        public int Id { get; set; }

        // 物料編號
        [Required]
        public string MaterialCode { get; set; } = null!;

        // 目前庫存數量
        public decimal Quantity { get; set; }

        // 安全庫存量
        public decimal SafetyStock { get; set; }

        // 最後更新時間
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // 物料關聯
        public Material Material { get; set; } = null!;
    }
}
