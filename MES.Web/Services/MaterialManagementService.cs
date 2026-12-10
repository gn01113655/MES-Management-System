using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MES.Web.Models;

namespace MES.Web.Services;

public class MaterialManagementService
{
    private readonly IHttpClientFactory _factory;
    private readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public MaterialManagementService(IHttpClientFactory factory) => _factory = factory;
    private HttpClient Client() => _factory.CreateClient("MES_API");

    private async Task<T?> ReadAsync<T>(HttpResponseMessage response)
    {
        using (response)
        {
            if (!response.IsSuccessStatusCode)
                throw new InvalidOperationException(await ErrorAsync(response));
            return await response.Content.ReadFromJsonAsync<T>(_json);
        }
    }

    private static async Task<string> ErrorAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("message", out var msg))
                return msg.GetString() ?? $"API 錯誤：{(int)response.StatusCode}";
            if (doc.RootElement.TryGetProperty("title", out var title))
                return title.GetString() ?? $"API 錯誤：{(int)response.StatusCode}";
        }
        catch (JsonException) { }
        return string.IsNullOrWhiteSpace(body)
            ? $"API 請求失敗，HTTP {(int)response.StatusCode}。"
            : body;
    }


    public async Task<List<DefectReasonDto>> GetDefectReasonsAsync(bool activeOnly = true)
    {
        using var response = await Client().GetAsync($"api/DefectReason?activeOnly={activeOnly.ToString().ToLowerInvariant()}");
        return await ReadAsync<List<DefectReasonDto>>(response) ?? [];
    }

    public async Task SaveDefectReasonAsync(DefectReasonDto dto, bool isNew)
    {
        var payload = new { defectCode = dto.DefectCode, defectName = dto.DefectName,
            category = dto.Category, isActive = dto.IsActive };
        var response = isNew
            ? await Client().PostAsJsonAsync("api/DefectReason", payload)
            : await Client().PutAsJsonAsync($"api/DefectReason/{dto.Id}", payload);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }

    public async Task DeactivateDefectReasonAsync(int id)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch, $"api/DefectReason/{id}/deactivate");
        using var response = await Client().SendAsync(request);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }

    public async Task<List<MaterialDto>> GetMaterialsAsync()
    {
        using var response = await Client().GetAsync("api/Material");
        return await ReadAsync<List<MaterialDto>>(response) ?? [];
    }
    public async Task<MaterialDto?> GetMaterialAsync(string code)
    {
        using var response = await Client().GetAsync($"api/Material/{Uri.EscapeDataString(code)}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        return await ReadAsync<MaterialDto>(response);
    }
    public async Task SaveMaterialAsync(MaterialDto dto, bool isNew)
    {
        var client = Client();
        var payload = new
        {
            materialCode = dto.MaterialCode,
            materialName = dto.MaterialName,
            specification = dto.Specification,
            unit = dto.Unit,
            materialType = dto.MaterialType,
            isActive = dto.IsActive
        };
        var response = isNew
            ? await client.PostAsJsonAsync("api/Material", payload)
            : await client.PutAsJsonAsync($"api/Material/{Uri.EscapeDataString(dto.MaterialCode)}", payload);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }
    public async Task DeactivateMaterialAsync(string code)
    {
        using var request = new HttpRequestMessage(HttpMethod.Patch,
            $"api/Material/{Uri.EscapeDataString(code)}/deactivate");
        using var response = await Client().SendAsync(request);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }

    public async Task<List<MaterialStockDto>> GetStocksAsync(string endpoint = "api/MaterialStock")
    {
        using var response = await Client().GetAsync(endpoint);
        return await ReadAsync<List<MaterialStockDto>>(response) ?? [];
    }
    public async Task<MaterialStockDto?> GetStockAsync(string code)
    {
        using var response = await Client().GetAsync($"api/MaterialStock/{Uri.EscapeDataString(code)}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        return await ReadAsync<MaterialStockDto>(response);
    }
    public async Task UpdateSafetyStockAsync(string code, decimal safetyStock)
    {
        using var response = await Client().PutAsJsonAsync(
            $"api/MaterialStock/{Uri.EscapeDataString(code)}/safety-stock",
            new MaterialSafetyStockDto { SafetyStock = safetyStock });
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }

    public async Task<List<MaterialTransactionDto>> GetTransactionsAsync(string? code = null)
    {
        var path = string.IsNullOrWhiteSpace(code)
            ? "api/MaterialTransaction"
            : $"api/MaterialTransaction/material/{Uri.EscapeDataString(code)}";
        using var response = await Client().GetAsync(path);
        return await ReadAsync<List<MaterialTransactionDto>>(response) ?? [];
    }
    public async Task CreateTransactionAsync(MaterialTransactionCreateDto dto)
    {
        using var response = await Client().PostAsJsonAsync("api/MaterialTransaction", dto);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }

    public async Task<List<ProductMaterialDto>> GetBomAsync(string productCode)
    {
        using var response = await Client().GetAsync($"api/ProductMaterial/product/{Uri.EscapeDataString(productCode)}");
        return await ReadAsync<List<ProductMaterialDto>>(response) ?? [];
    }
    public async Task SaveBomAsync(ProductMaterialEditDto dto, bool isNew)
    {
        var payload = new
        {
            productCode = dto.ProductCode,
            materialCode = dto.MaterialCode,
            requiredQuantity = dto.RequiredQuantity
        };
        var response = isNew
            ? await Client().PostAsJsonAsync("api/ProductMaterial", payload)
            : await Client().PutAsJsonAsync($"api/ProductMaterial/{dto.Id}", payload);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }
    public async Task DeleteBomAsync(int id)
    {
        using var response = await Client().DeleteAsync($"api/ProductMaterial/{id}");
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }

    public async Task<List<ProductDto>> GetProductsAsync()
    {
        using var response = await Client().GetAsync("api/Product");
        return await ReadAsync<List<ProductDto>>(response) ?? [];
    }

    // 工單管理
    public async Task<List<WorkOrderDto>> GetWorkOrdersAsync()
    {
        using var response = await Client().GetAsync("api/WorkOrder");
        return await ReadAsync<List<WorkOrderDto>>(response) ?? [];
    }
    public async Task<WorkOrderDto?> GetWorkOrderAsync(int id)
    {
        using var response = await Client().GetAsync($"api/WorkOrder/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        return await ReadAsync<WorkOrderDto>(response);
    }
    public async Task<WorkOrderDto> CreateWorkOrderAsync(WorkOrderCreateDto dto)
    {
        using var response = await Client().PostAsJsonAsync("api/WorkOrder", dto);
        return await ReadAsync<WorkOrderDto>(response)
            ?? throw new InvalidOperationException("API 未回傳建立後的工單資料。");
    }
    public async Task<WorkOrderDto> WorkOrderActionAsync(int id, string action, object? payload = null)
    {
        using var response = await Client().PostAsJsonAsync($"api/WorkOrder/{id}/{action}", payload ?? new { });
        return await ReadAsync<WorkOrderDto>(response) ?? throw new InvalidOperationException("API 未回傳工單資料。");
    }

    // 工單修改
    public async Task<WorkOrderDto> UpdateWorkOrderAsync(int id, WorkOrderUpdateDto dto)
    {
        using var response = await Client().PutAsJsonAsync($"api/WorkOrder/{id}", dto);
        return await ReadAsync<WorkOrderDto>(response)
            ?? throw new InvalidOperationException("API 未回傳更新後的工單資料。");
    }

    // 工單派工
    public async Task<List<WorkOrderDispatchDto>> GetWorkOrderDispatchesAsync()
    {
        using var response = await Client().GetAsync("api/work-order-dispatches");
        return await ReadAsync<List<WorkOrderDispatchDto>>(response) ?? [];
    }

    public async Task<WorkOrderDispatchDto> CreateWorkOrderDispatchAsync(WorkOrderDispatchCreateDto dto)
    {
        using var response = await Client().PostAsJsonAsync("api/work-order-dispatches", dto);
        return await ReadAsync<WorkOrderDispatchDto>(response)
            ?? throw new InvalidOperationException("API 未回傳派工資料。");
    }

    public async Task<WorkOrderDispatchDto> DispatchActionAsync(int id, string action)
    {
        using var response = await Client().PostAsync($"api/work-order-dispatches/{id}/{action}", null);
        return await ReadAsync<WorkOrderDispatchDto>(response)
            ?? throw new InvalidOperationException("API 未回傳派工資料。");
    }

    public async Task<WorkOrderDispatchDto> CancelWorkOrderDispatchAsync(int id, string reason)
    {
        using var response = await Client().PostAsJsonAsync($"api/work-order-dispatches/{id}/cancel", new { reason });
        return await ReadAsync<WorkOrderDispatchDto>(response)
            ?? throw new InvalidOperationException("API 未回傳取消後的派工資料。");
    }

    // 生產管理：查詢現場報工紀錄（獨立於工單管理頁面）
    public async Task<List<ProductionReportDto>> GetProductionReportsAsync(int? workOrderId = null)
    {
        var path = "api/production-reporting";
        if (workOrderId.HasValue) path += $"?workOrderId={workOrderId.Value}";
        using var response = await Client().GetAsync(path);
        return await ReadAsync<List<ProductionReportDto>>(response) ?? [];
    }

    // 生產報工：先建立報工單，再登記良品、不良品數量
    public async Task<ProductionReportDto> StartProductionReportAsync(ProductionReportStartDto dto)
    {
        using var response = await Client().PostAsJsonAsync("api/production-reporting/start", dto);
        return await ReadAsync<ProductionReportDto>(response)
            ?? throw new InvalidOperationException("API 未回傳報工單資料。");
    }

    public async Task<ProductionReportDto> CompleteProductionReportAsync(int id, ProductionReportCompleteDto dto)
    {
        using var response = await Client().PostAsJsonAsync($"api/production-reporting/{id}/complete", dto);
        return await ReadAsync<ProductionReportDto>(response)
            ?? throw new InvalidOperationException("API 未回傳報工結果。");
    }

    public async Task CancelProductionReportAsync(int id, string reason)
    {
        using var response = await Client().PostAsJsonAsync($"api/production-reporting/{id}/cancel", new { reason });
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }
    // 設備管理
    public async Task<List<EquipmentDto>> GetEquipmentsAsync(string? workstationCode = null)
    {
        var url = "api/equipments" + (string.IsNullOrWhiteSpace(workstationCode) ? "" : "?workstationCode=" + Uri.EscapeDataString(workstationCode));
        return await ReadAsync<List<EquipmentDto>>(await Client().GetAsync(url)) ?? [];
    }
    public async Task SaveEquipmentAsync(EquipmentDto dto, bool isNew)
    {
        var response = isNew ? await Client().PostAsJsonAsync("api/equipments", dto) : await Client().PutAsJsonAsync($"api/equipments/{Uri.EscapeDataString(dto.EquipmentCode)}", dto);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }
    public async Task ChangeEquipmentStatusAsync(string code, string status)
    {
        using var response = await Client().PatchAsJsonAsync($"api/equipments/{Uri.EscapeDataString(code)}/status", new { status });
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }
}
