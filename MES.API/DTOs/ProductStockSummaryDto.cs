namespace MES.API.DTOs
{
    public class ProductStockSummaryDto
    {
        public bool IsLowStock { get; set; }

        public int ProductCount { get; set; }

        public int TotalStock { get; set; }

        public double AverageStock { get; set; }
    }
}