namespace MES.API.DTOs
{
    public class ProductResponseDto
    {
        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public int StockQuantity { get; set; }

        // 樂觀併發控制
        public byte[] RowVersion { get; set; } = null!;
    }
}