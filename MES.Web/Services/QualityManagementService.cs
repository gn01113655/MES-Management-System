using System.Net.Http.Json;using System.Text.Json;using MES.Web.Models;
namespace MES.Web.Services;
public class QualityManagementService { private readonly IHttpClientFactory _f; private readonly JsonSerializerOptions _j=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=true}; public QualityManagementService(IHttpClientFactory f)=>_f=f; private HttpClient C()=>_f.CreateClient("MES_API");



    private async Task<T?> Read<T>(HttpResponseMessage r)
    {
        using (r)
        {
            if (!r.IsSuccessStatusCode)
            {
                var b = await r.Content.ReadAsStringAsync();

                try
                {
                    using var d = JsonDocument.Parse(b);

                    if (d.RootElement.TryGetProperty("message", out var m))
                        throw new InvalidOperationException(m.GetString());
                }
                catch (JsonException)
                {
                }

                throw new InvalidOperationException(b);
            }

            return await r.Content.ReadFromJsonAsync<T>(_j);
        }
    }



    public async Task<List<InspectionItemDto>> Items()=>await Read<List<InspectionItemDto>>(await C().GetAsync("api/quality/items"))??[];
 public async Task SaveItem(InspectionItemDto d,bool isNew){var r=isNew?await C().PostAsJsonAsync("api/quality/items",d):await C().PutAsJsonAsync($"api/quality/items/{d.Id}",d);await Read<InspectionItemDto>(r);}
 public async Task<List<InspectionSpecificationDto>> Specs()=>await Read<List<InspectionSpecificationDto>>(await C().GetAsync("api/quality/specifications"))??[];
 public async Task SaveSpec(InspectionSpecificationSaveDto d)=>await Read<InspectionSpecificationDto>(await C().PostAsJsonAsync("api/quality/specifications",d));
 public async Task<List<WorkOrderDto>> WorkOrders()=>await Read<List<WorkOrderDto>>(await C().GetAsync("api/WorkOrder"))??[];
 public async Task<List<InspectionRecordDto>> Records()=>await Read<List<InspectionRecordDto>>(await C().GetAsync("api/quality/records"))??[];
 public async Task CreateRecord(InspectionRecordCreateDto d)=>await Read<JsonElement>(await C().PostAsJsonAsync("api/quality/records",d));

 public async Task<List<QualityAbnormalityDto>> Abnormalities() =>
     await Read<List<QualityAbnormalityDto>>(await C().GetAsync("api/quality/abnormalities")) ?? [];

 public async Task<QualityAbnormalityDto?> Abnormality(int id) =>
     await Read<QualityAbnormalityDto>(await C().GetAsync($"api/quality/abnormalities/{id}"));

 public async Task UpdateAbnormalityStatus(int id, string status) =>
     await Read<JsonElement>(await C().PutAsJsonAsync($"api/quality/abnormalities/{id}/status",
         new QualityAbnormalityStatusUpdateDto { Status = status }));

 public async Task<QualityAbnormalityActionDto?> AddAbnormalityAction(int id, QualityAbnormalityActionCreateDto dto) =>
     await Read<QualityAbnormalityActionDto>(await C().PostAsJsonAsync($"api/quality/abnormalities/{id}/actions", dto));

 public async Task<List<QualityAbnormalityActionDto>> AbnormalityActions(int id) =>
     await Read<List<QualityAbnormalityActionDto>>(await C().GetAsync($"api/quality/abnormalities/{id}/actions")) ?? [];

 public async Task<QualityReinspectionDto?> AddReinspection(int id, QualityReinspectionCreateDto dto) =>
     await Read<QualityReinspectionDto>(await C().PostAsJsonAsync($"api/quality/abnormalities/{id}/reinspections", dto));

    public async Task<List<QualityReinspectionDto>> Reinspections(int id) =>
        await Read<List<QualityReinspectionDto>>(
            await C().GetAsync($"api/quality/abnormalities/{id}/reinspections")) ?? [];
}
