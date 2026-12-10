using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class ProductUpdateDto
    {
        [Required]
        public string ProductName { get; set; }

        [Range(0, 1000000)]
        public int StockQuantity { get; set; }

        // 樂觀併發控制
        [Required]
        public byte[] RowVersion { get; set; } = null!;
    }
}