using System.Net.Http.Json;
using MES.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MES.Web.Controllers;

[Authorize(Policy = "Roles.Manage")]
public class RoleManagementController : Controller
{
    private readonly IHttpClientFactory _factory;
    public RoleManagementController(IHttpClientFactory factory) => _factory = factory;
    private HttpClient Api => _factory.CreateClient("MES_API");

    public async Task<IActionResult> Index()
    {
        using var response = await Api.GetAsync("api/security/roles");
        if (!response.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = await ReadApiError(response, "無法取得角色清單。");
            return View(new RoleManagementIndexViewModel());
        }
        var roles = await response.Content.ReadFromJsonAsync<List<ManagedRoleViewModel>>() ?? new();
        return View(new RoleManagementIndexViewModel { Roles = roles });
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateManagedRoleViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateManagedRoleViewModel model)
    {
        model.RoleCode = (model.RoleCode ?? string.Empty).Trim().ToUpperInvariant();
        model.RoleName = (model.RoleName ?? string.Empty).Trim();
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(model.RoleCode, "^[A-Z][A-Z0-9_-]{1,49}$"))
            ModelState.AddModelError(nameof(model.RoleCode), "角色代碼須為 2 至 50 個字元，以英文字母開頭，只能包含英文字母、數字、底線或連字號。");
        if (string.IsNullOrWhiteSpace(model.RoleName) || model.RoleName.Length > 100)
            ModelState.AddModelError(nameof(model.RoleName), "角色名稱不可空白，且不可超過 100 個字元。");
        if (model.Description?.Length > 500)
            ModelState.AddModelError(nameof(model.Description), "角色描述不可超過 500 個字元。");
        if (!ModelState.IsValid) return View(model);

        using var response = await Api.PostAsJsonAsync("api/security/roles", new
        {
            model.RoleCode, model.RoleName, model.Description
        });
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await ReadApiError(response, "建立角色失敗。"));
            return View(model);
        }
        TempData["SuccessMessage"] = "角色建立成功。接著可設定此角色的權限。";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var roles = await GetRoles();
        var role = roles?.FirstOrDefault(x => x.Id == id);
        if (role == null) return NotFound();
        if (role.IsSystem)
        {
            TempData["ErrorMessage"] = "系統角色不可修改。";
            return RedirectToAction(nameof(Index));
        }
        return View(new EditManagedRoleViewModel { Id = role.Id, RoleCode = role.RoleCode, RoleName = role.RoleName, Description = role.Description });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditManagedRoleViewModel model)
    {
        model.RoleName = (model.RoleName ?? string.Empty).Trim();
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        if (string.IsNullOrWhiteSpace(model.RoleName) || model.RoleName.Length > 100)
            ModelState.AddModelError(nameof(model.RoleName), "角色名稱不可空白，且不可超過 100 個字元。");
        if (model.Description?.Length > 500)
            ModelState.AddModelError(nameof(model.Description), "角色描述不可超過 500 個字元。");
        if (!ModelState.IsValid) return View(model);

        using var response = await Api.PutAsJsonAsync($"api/security/roles/{model.Id}", new { model.RoleName, model.Description });
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await ReadApiError(response, "修改角色失敗。"));
            return View(model);
        }
        TempData["SuccessMessage"] = "角色資料更新成功。";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        using var response = await Api.DeleteAsync($"api/security/roles/{id}");
        if (!response.IsSuccessStatusCode)
            TempData["ErrorMessage"] = await ReadApiError(response, "刪除角色失敗。");
        else
            TempData["SuccessMessage"] = "角色刪除成功。";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "Permissions.Manage")]
    public async Task<IActionResult> Permissions(int id)
    {
        var roles = await GetRoles();
        var role = roles?.FirstOrDefault(x => x.Id == id);
        if (role == null) return NotFound();
        var permissionsResponse = await Api.GetAsync("api/security/permissions");
        var selectedResponse = await Api.GetAsync($"api/security/roles/{id}/permissions");
        if (!permissionsResponse.IsSuccessStatusCode || !selectedResponse.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = "無法載入權限資料，請確認管理權限。";
            return RedirectToAction(nameof(Index));
        }
        var permissions = await permissionsResponse.Content.ReadFromJsonAsync<List<ManagedPermissionViewModel>>() ?? new();
        var selected = await selectedResponse.Content.ReadFromJsonAsync<List<int>>() ?? new();
        return View(new RolePermissionsViewModel
        {
            RoleId = role.Id, RoleCode = role.RoleCode, RoleName = role.RoleName,
            Description = role.Description, IsSystem = role.IsSystem,
            Permissions = permissions, SelectedPermissionIds = selected
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Policy = "Permissions.Manage")]
    public async Task<IActionResult> Permissions(RolePermissionsViewModel model)
    {
        var roles = await GetRoles();
        var role = roles?.FirstOrDefault(x => x.Id == model.RoleId);
        if (role == null) return NotFound();
        if (role.IsSystem)
        {
            TempData["ErrorMessage"] = "系統角色權限不可修改。";
            return RedirectToAction(nameof(Index));
        }
        using var response = await Api.PutAsJsonAsync($"api/security/roles/{model.RoleId}/permissions", new
        {
            permissionIds = (model.SelectedPermissionIds ?? new()).Distinct().ToList()
        });
        if (!response.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = await ReadApiError(response, "儲存角色權限失敗。");
            return RedirectToAction(nameof(Permissions), new { id = model.RoleId });
        }
        TempData["SuccessMessage"] = "角色權限更新成功。";
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<ManagedRoleViewModel>?> GetRoles()
    {
        using var response = await Api.GetAsync("api/security/roles");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<List<ManagedRoleViewModel>>() ?? new();
    }

    private static async Task<string> ReadApiError(HttpResponseMessage response, string fallback)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<ApiError>();
            return body?.Message ?? $"{fallback} (HTTP {(int)response.StatusCode})";
        }
        catch { return $"{fallback} (HTTP {(int)response.StatusCode})"; }
    }

    private sealed class ApiError { public string? Message { get; set; } }
}
