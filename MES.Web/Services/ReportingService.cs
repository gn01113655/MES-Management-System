using System.Net.Http.Json;
using System.Text.Json;
using MES.Web.Models;

namespace MES.Web.Services;

public class ReportingService
{
    private readonly IHttpClientFactory _factory;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };
    public ReportingService(IHttpClientFactory factory) => _factory = factory;

    public async Task<ProductionPerformanceDto> GetProductionAsync(DateTime start, DateTime end)
    {
        var client = _factory.CreateClient("MES_API");
        var url = $"api/reporting/production?startDate={start:yyyy-MM-dd}&endDate={end:yyyy-MM-dd}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var message))
                    throw new InvalidOperationException(message.GetString() ?? "報表 API 發生錯誤。");
            }
            catch (JsonException) { }
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(body) ? $"報表 API 請求失敗：{(int)response.StatusCode}" : body);
        }
        return await response.Content.ReadFromJsonAsync<ProductionPerformanceDto>(_json)
            ?? throw new InvalidOperationException("生產績效 API 回傳空資料，無法判定為有效的零筆結果。");
    }
}
