using System.Net.Http.Json;
using MES.Web.Models;
namespace MES.Web.Services;
public class WorkOrderAnalysisService
{
    private readonly IHttpClientFactory _factory;
    public WorkOrderAnalysisService(IHttpClientFactory factory) => _factory = factory;
    public async Task<WorkOrderAnalysisDto> GetAsync(DateTime startDate, DateTime endDate)
    {
        var client = _factory.CreateClient("MES_API");
        var url = $"api/work-order-analysis?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(body)
                ? $"工單分析 API 請求失敗：{(int)response.StatusCode}" : body);
        }

        return await response.Content.ReadFromJsonAsync<WorkOrderAnalysisDto>()
            ?? throw new InvalidOperationException("工單分析 API 回傳空資料，無法判定為有效的零筆結果。");
    }
}
