using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class ProductReceiptDto
    {
        [Required]
        public string ProductCode { get; set; }

        [Range(1, 1000000)]
        public int ReceiptQuantity { get; set; }
    }
}