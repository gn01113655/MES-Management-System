using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class Product
    {
        [Key]
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int StockQuantity { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; } = null!;
    }
}