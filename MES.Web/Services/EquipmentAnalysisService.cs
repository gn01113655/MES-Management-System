using System.Net.Http.Json;
using System.Text.Json;
using MES.Web.Models;

namespace MES.Web.Services;

public class EquipmentAnalysisService
{
    private readonly IHttpClientFactory _factory;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };
    public EquipmentAnalysisService(IHttpClientFactory factory) => _factory = factory;

    public async Task<EquipmentAnalysisDto> GetAsync(DateTime startDate, DateTime endDate, string? equipmentCode)
    {
        var client = _factory.CreateClient("MES_API");
        var url = $"api/equipment-analysis?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";
        if (!string.IsNullOrWhiteSpace(equipmentCode)) url += $"&equipmentCode={Uri.EscapeDataString(equipmentCode)}";
        using var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var message))
                    throw new InvalidOperationException(message.GetString() ?? "設備分析 API 發生錯誤。");
            }
            catch (JsonException) { }
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(body) ? $"設備分析 API 請求失敗：{(int)response.StatusCode}" : body);
        }
        return await response.Content.ReadFromJsonAsync<EquipmentAnalysisDto>(_json)
            ?? throw new InvalidOperationException("設備分析 API 回傳空資料，無法判定為有效的零筆結果。");
    }

    public async Task<List<EquipmentDto>> GetEquipmentsAsync()
    {
        var client = _factory.CreateClient("MES_API");
        using var response = await client.GetAsync("api/equipments");
        if (!response.IsSuccessStatusCode) return new List<EquipmentDto>();
        return await response.Content.ReadFromJsonAsync<List<EquipmentDto>>(_json) ?? new List<EquipmentDto>();
    }
}
