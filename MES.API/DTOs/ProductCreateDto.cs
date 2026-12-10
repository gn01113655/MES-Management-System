using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class ProductCreateDto
    {
        [Required]
        public string ProductCode { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Range(0, 1000000)]
        public int StockQuantity { get; set; }
    }
}