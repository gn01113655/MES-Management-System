using System.Net.Http.Json;
using MES.Web.Models;

namespace MES.Web.Services;

public class InventoryAnalysisService
{
    private readonly IHttpClientFactory _factory;
    public InventoryAnalysisService(IHttpClientFactory factory) => _factory = factory;

    public async Task<InventoryAnalysisDto> GetAsync(DateTime start, DateTime end)
    {
        var client = _factory.CreateClient("MES_API");
        var url = $"api/inventory-analysis?startDate={start:yyyy-MM-dd}&endDate={end:yyyy-MM-dd}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(body)
                ? $"庫存分析 API 請求失敗：{(int)response.StatusCode}" : body);
        }
        return await response.Content.ReadFromJsonAsync<InventoryAnalysisDto>()
            ?? throw new InvalidOperationException("庫存分析 API 回傳空資料，無法判定為有效的零筆結果。");
    }
}
