
using System;

namespace MES.API.DTOs
{
    public class StockTransactionDto
    {
        public int Id { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string TransactionType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public DateTime TransactionDate { get; set; }
    }
}
