using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MES.Web.Models;

namespace MES.Web.Services;

public class ProcessManagementService
{
    private readonly IHttpClientFactory _factory;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };
    public ProcessManagementService(IHttpClientFactory factory) => _factory = factory;
    private HttpClient Client() => _factory.CreateClient("MES_API");

    private async Task<T?> ReadAsync<T>(HttpResponseMessage response)
    {
        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                try
                {
                    using var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("message", out var message))
                        throw new InvalidOperationException(message.GetString());
                    if (doc.RootElement.TryGetProperty("title", out var title))
                        throw new InvalidOperationException(title.GetString());
                }
                catch (JsonException) { }

                throw new InvalidOperationException(string.IsNullOrWhiteSpace(body)
                    ? $"API 錯誤：{(int)response.StatusCode}" : body);
            }

            return await response.Content.ReadFromJsonAsync<T>(_json);
        }
    }

    public async Task<List<WorkstationDto>> GetWorkstationsAsync() =>
        await ReadAsync<List<WorkstationDto>>(await Client().GetAsync("api/process-management/workstations")) ?? [];
    public async Task SaveWorkstationAsync(WorkstationDto dto, bool isNew)
    {
        var response = isNew ? await Client().PostAsJsonAsync("api/process-management/workstations", dto)
            : await Client().PutAsJsonAsync($"api/process-management/workstations/{Uri.EscapeDataString(dto.WorkstationCode)}", dto);
        await ReadAsync<WorkstationDto>(response);
    }
    public async Task<List<ProcessDto>> GetProcessesAsync() =>
        await ReadAsync<List<ProcessDto>>(await Client().GetAsync("api/process-management/processes")) ?? [];
    public async Task SaveProcessAsync(ProcessDto dto, bool isNew)
    {
        var response = isNew ? await Client().PostAsJsonAsync("api/process-management/processes", dto)
            : await Client().PutAsJsonAsync($"api/process-management/processes/{Uri.EscapeDataString(dto.ProcessCode)}", dto);
        await ReadAsync<ProcessDto>(response);
    }
    public async Task<List<ProductRoutingDto>> GetRoutingsAsync(string? productCode = null)
    {
        var path = "api/process-management/routings";
        if (!string.IsNullOrWhiteSpace(productCode)) path += $"?productCode={Uri.EscapeDataString(productCode)}";
        return await ReadAsync<List<ProductRoutingDto>>(await Client().GetAsync(path)) ?? [];
    }
    public async Task SaveRoutingAsync(ProductRoutingSaveDto dto)
    {
        await ReadAsync<ProductRoutingDto>(await Client().PostAsJsonAsync("api/process-management/routings", dto));
    }
    public async Task DeactivateRoutingAsync(int id)
    {
        using var response=await Client().PostAsync($"api/process-management/routings/{id}/deactivate", null);
        if(!response.IsSuccessStatusCode) await ReadAsync<object>(response);
    }
    public async Task UpdateWorkOrderRoutingStepAsync(int workOrderId, int stepId, bool start)
    {
        var action=start ? "start" : "complete";
        using var response=await Client().PostAsync($"api/WorkOrder/{workOrderId}/routing-steps/{stepId}/{action}", null);
        await ReadAsync<WorkOrderDto>(response);
    }
}
