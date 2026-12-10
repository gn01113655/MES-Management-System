using System.Net; using System.Net.Http.Json; using System.Text.Json; using MES.Web.Models;
namespace MES.Web.Services;
public class EquipmentFaultService
{
 private readonly IHttpClientFactory _factory; private readonly JsonSerializerOptions _json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=true};
 public EquipmentFaultService(IHttpClientFactory f)=>_factory=f; private HttpClient Client()=>_factory.CreateClient("MES_API");
 private async Task<T?> Read<T>(HttpResponseMessage r){using(r){if(!r.IsSuccessStatusCode)throw new InvalidOperationException(await Error(r));return await r.Content.ReadFromJsonAsync<T>(_json);}}
 private static async Task<string> Error(HttpResponseMessage r){var b=await r.Content.ReadAsStringAsync();try{using var d=JsonDocument.Parse(b);if(d.RootElement.TryGetProperty("message",out var m))return m.GetString()??$"API 錯誤 {(int)r.StatusCode}";}catch{}return string.IsNullOrWhiteSpace(b)?$"API 請求失敗 {(int)r.StatusCode}":b;}
 public async Task<List<EquipmentFaultDto>> GetAll()=>await Read<List<EquipmentFaultDto>>(await Client().GetAsync("api/equipment-faults"))??new();
 public async Task<List<EquipmentDto>> GetEquipments()=>await Read<List<EquipmentDto>>(await Client().GetAsync("api/equipments"))??new();
 public async Task Create(EquipmentFaultDto d){using var r=await Client().PostAsJsonAsync("api/equipment-faults",d);if(!r.IsSuccessStatusCode)throw new InvalidOperationException(await Error(r));}
 public async Task Action(int id,string action,object? payload=null){using var r=await Client().PostAsJsonAsync($"api/equipment-faults/{id}/{action}",payload??new{});if(!r.IsSuccessStatusCode)throw new InvalidOperationException(await Error(r));}
}
