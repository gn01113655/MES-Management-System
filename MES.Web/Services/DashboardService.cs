using System.Net.Http.Json;
using MES.Web.ViewModels;

namespace MES.Web.Services
{
    public class DashboardService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<DashboardSummaryViewModel> GetDashboardSummaryAsync()
        {
            // 取得 MES_API HttpClient
            var client = _httpClientFactory.CreateClient("MES_API");

            // 呼叫 MES.API Dashboard
            using var response = await client.GetAsync("api/Dashboard/summary");

            // 檢查 API 是否成功回應
            response.EnsureSuccessStatusCode();

            // 將 JSON 轉換成 ViewModel
            var result = await response.Content
                .ReadFromJsonAsync<DashboardSummaryViewModel>();

            return result ?? throw new InvalidOperationException(
                "MES.API 未回傳 Dashboard 資料。");
        }
    }
}