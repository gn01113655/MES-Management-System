
using System.Net.Http.Json;
using MES.Web.Models;
using MES.Web.Services.Interfaces;

namespace MES.Web.Services
{
    public class StockTransactionService : IStockTransactionService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StockTransactionService(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // 查詢全部庫存異動紀錄
        public async Task<List<StockTransactionDto>>
            GetAllTransactionsAsync()
        {
            var client = _httpClientFactory.CreateClient("MES_API");

            var result = await client.GetFromJsonAsync<List<StockTransactionDto>>(
                "api/StockTransaction");

            return result ?? new List<StockTransactionDto>();
        }

        // 查詢指定產品的庫存異動紀錄
        public async Task<List<StockTransactionDto>>
            GetTransactionsByProductCodeAsync(string productCode)
        {
            var client = _httpClientFactory.CreateClient("MES_API");

            var result = await client.GetFromJsonAsync<List<StockTransactionDto>>(
                $"api/StockTransaction/{Uri.EscapeDataString(productCode)}");

            return result ?? new List<StockTransactionDto>();
        }
    }
}
