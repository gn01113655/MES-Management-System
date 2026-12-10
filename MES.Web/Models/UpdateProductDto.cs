
using System.ComponentModel.DataAnnotations;

namespace MES.Web.Models
{
    public class UpdateProductDto
    {
        [Required(ErrorMessage = "請輸入商品名稱")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "庫存數量不可小於 0")]
        public int StockQuantity { get; set; }

        // 樂觀並行控制
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
