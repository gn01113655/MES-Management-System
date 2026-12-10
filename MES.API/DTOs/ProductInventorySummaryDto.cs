namespace MES.API.DTOs
{
    public class ProductInventorySummaryDto
    {
        public string ProductCode { get; set; }

        public string ProductName { get; set; }

        public int CurrentStock { get; set; }

        public int TotalInbound { get; set; }

        public int TotalOutbound { get; set; }
    }
}