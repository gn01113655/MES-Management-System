
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MES.API.Models
{
    public class ProductMaterial
    {
        // BOM 編號
        [Key]
        public int Id { get; set; }

        // 產品編號
        [Required]
        public string ProductCode { get; set; } = null!;

        // 物料編號
        [Required]
        public string MaterialCode { get; set; } = null!;

        // 每生產一個產品需要使用的物料數量
        public decimal RequiredQuantity { get; set; }

        // 導覽屬性由 EF Core 關聯載入，不要求 API POST 傳入
        [ValidateNever]
        public Product Product { get; set; } = null!;

        [ValidateNever]
        public Material Material { get; set; } = null!;
    }
}
