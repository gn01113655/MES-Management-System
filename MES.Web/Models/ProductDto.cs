namespace MES.Web.Models
{
    public class ProductDto
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public int StockQuantity { get; set; }

        // 樂觀並行控制
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}