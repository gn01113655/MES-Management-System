
using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class Material
    {
        // 物料編號（主鍵）
        [Key]
        [Required]
        [MaxLength(30)]
        public string MaterialCode { get; set; } = null!;

        // 物料名稱
        [Required]
        [MaxLength(100)]
        public string MaterialName { get; set; } = null!;

        // 物料規格
        [MaxLength(200)]
        public string? Specification { get; set; }

        // 計量單位：PCS、KG、M、L
        [Required]
        [MaxLength(20)]
        public string Unit { get; set; } = null!;

        // 物料類型：RawMaterial、Component、Consumable
        [Required]
        [MaxLength(30)]
        public string MaterialType { get; set; } = null!;

        // 是否啟用
        public bool IsActive { get; set; } = true;

        // 建立時間
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
