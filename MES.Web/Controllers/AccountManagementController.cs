using System.Net.Http.Json;
using System.Security.Claims;
using MES.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MES.Web.Controllers;

[Authorize(Policy = "Users.Manage")]
public class AccountManagementController : Controller
{
    private readonly IHttpClientFactory _factory;
    public AccountManagementController(IHttpClientFactory factory) => _factory = factory;

    private HttpClient Api => _factory.CreateClient("MES_API");

    public async Task<IActionResult> Index()
    {
        using var response = await Api.GetAsync("api/security/users");
        if (!response.IsSuccessStatusCode)
            return await ApiFailure(response, "無法取得帳號清單。");

        var users = await response.Content.ReadFromJsonAsync<List<ManagedUserViewModel>>() ?? new();
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        return View(new AccountManagementIndexViewModel { Users = users, CurrentUserId = currentUserId });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateManagedUserViewModel();
        if (!await LoadAssignableRoles(model.AvailableRoles))
        { TempData["ErrorMessage"] = "無法載入角色清單。"; return RedirectToAction(nameof(Index)); }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateManagedUserViewModel model)
    {
        await LoadAssignableRoles(model.AvailableRoles);
        if (model.RoleIds == null || model.RoleIds.Count == 0)
            ModelState.AddModelError(nameof(model.RoleIds), "請至少選擇一個角色。");
        else if (model.RoleIds.Any(id => model.AvailableRoles.All(role => role.Id != id)))
            ModelState.AddModelError(nameof(model.RoleIds), "不可指派不存在或受保護的系統管理員角色。");
        if (!ModelState.IsValid) return View(model);

        using var response = await Api.PostAsJsonAsync("api/security/users", new
        {
            model.UserName, model.DisplayName, model.Password, roleIds = model.RoleIds
        });
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await ReadApiError(response, "建立帳號失敗。"));
            await LoadAssignableRoles(model.AvailableRoles);
            return View(model);
        }

        TempData["SuccessMessage"] = "帳號建立成功。";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> AssignRoles(int id)
    {
        var (users, roles) = await LoadUsersAndRoles();
        if (users == null || roles == null) return RedirectToAction(nameof(Index));
        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();
        if (user.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "為避免管理員權限遭意外移除，系統管理員帳號不開放一般角色指派操作。";
            return RedirectToAction(nameof(Index));
        }

        return View(new AssignUserRolesViewModel
        {
            UserId = user.Id,
            UserName = user.UserName,
            DisplayName = user.DisplayName,
            SelectedRoleIds = roles.Where(r => user.Roles.Contains(r.RoleCode, StringComparer.OrdinalIgnoreCase)).Select(r => r.Id).ToList(),
            AvailableRoles = roles.Where(r => !string.Equals(r.RoleCode, "Admin", StringComparison.OrdinalIgnoreCase)).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRoles(AssignUserRolesViewModel model)
    {
        var (users, roles) = await LoadUsersAndRoles();
        if (users == null || roles == null) return RedirectToAction(nameof(Index));
        var user = users.FirstOrDefault(x => x.Id == model.UserId);
        if (user == null) return NotFound();
        if (user.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "系統管理員帳號不可透過此頁面修改角色。";
            return RedirectToAction(nameof(Index));
        }
        model.UserName = user.UserName;
        model.DisplayName = user.DisplayName;
        model.AvailableRoles = roles.Where(r => !string.Equals(r.RoleCode, "Admin", StringComparison.OrdinalIgnoreCase)).ToList();
        if (model.SelectedRoleIds == null || model.SelectedRoleIds.Count == 0)
            ModelState.AddModelError(nameof(model.SelectedRoleIds), "請至少選擇一個角色。");
        else if (model.SelectedRoleIds.Any(id => model.AvailableRoles.All(role => role.Id != id)))
            ModelState.AddModelError(nameof(model.SelectedRoleIds), "不可指派不存在或受保護的系統管理員角色。");
        if (!ModelState.IsValid) return View(model);

        using var response = await Api.PutAsJsonAsync($"api/security/users/{model.UserId}/roles", new { roleIds = model.SelectedRoleIds });
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await ReadApiError(response, "角色指派失敗。"));
            return View(model);
        }
        TempData["SuccessMessage"] = "使用者角色更新成功。";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(int id)
    {
        var (users, _) = await LoadUsersAndRoles();
        if (users == null) return RedirectToAction(nameof(Index));

        var user = users.FirstOrDefault(x => x.Id == id);
        if (user == null) return NotFound();
        if (user.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "系統管理員帳號不開放透過此頁面重設密碼。";
            return RedirectToAction(nameof(Index));
        }

        return View(new ResetManagedUserPasswordViewModel
        {
            UserId = user.Id,
            UserName = user.UserName,
            DisplayName = user.DisplayName
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetManagedUserPasswordViewModel model)
    {
        var (users, _) = await LoadUsersAndRoles();
        if (users == null) return RedirectToAction(nameof(Index));

        var user = users.FirstOrDefault(x => x.Id == model.UserId);
        if (user == null) return NotFound();
        if (user.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "系統管理員帳號不開放透過此頁面重設密碼。";
            return RedirectToAction(nameof(Index));
        }

        model.UserName = user.UserName;
        model.DisplayName = user.DisplayName;
        if (!ModelState.IsValid) return View(model);

        using var response = await Api.PutAsJsonAsync(
            $"api/security/users/{model.UserId}/password",
            new { newPassword = model.NewPassword });

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, await ReadApiError(response, "重設密碼失敗。"));
            return View(model);
        }

        TempData["SuccessMessage"] = $"帳號 {user.UserName} 的密碼已重設。該使用者必須使用新密碼重新登入。";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, bool isActive)
    {
        var (users, _) = await LoadUsersAndRoles();
        var target = users?.FirstOrDefault(x => x.Id == id);
        if (target == null)
        {
            TempData["ErrorMessage"] = "找不到指定帳號。";
            return RedirectToAction(nameof(Index));
        }
        if (target.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "系統管理員帳號受到保護，不可透過此頁面停用或啟用。";
            return RedirectToAction(nameof(Index));
        }
        using var response = await Api.PutAsJsonAsync($"api/security/users/{id}/status", new { isActive });
        if (!response.IsSuccessStatusCode)
            TempData["ErrorMessage"] = await ReadApiError(response, "帳號狀態更新失敗。");
        else
            TempData["SuccessMessage"] = isActive ? "帳號已啟用。" : "帳號已停用。";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> LoadAssignableRoles(List<ManagedRoleViewModel> target)
    {
        using var response = await Api.GetAsync("api/security/roles");
        if (!response.IsSuccessStatusCode) return false;
        var roles = await response.Content.ReadFromJsonAsync<List<ManagedRoleViewModel>>() ?? new();
        target.Clear();
        target.AddRange(roles.Where(r => !string.Equals(r.RoleCode, "Admin", StringComparison.OrdinalIgnoreCase)));
        return true;
    }

    private async Task<(List<ManagedUserViewModel>? Users, List<ManagedRoleViewModel>? Roles)> LoadUsersAndRoles()
    {
        var usersResponse = await Api.GetAsync("api/security/users");
        var rolesResponse = await Api.GetAsync("api/security/roles");
        if (!usersResponse.IsSuccessStatusCode || !rolesResponse.IsSuccessStatusCode)
        {
            TempData["ErrorMessage"] = "無法載入帳號或角色資料，請確認管理權限。";
            return (null, null);
        }
        var users = await usersResponse.Content.ReadFromJsonAsync<List<ManagedUserViewModel>>() ?? new();
        var roles = await rolesResponse.Content.ReadFromJsonAsync<List<ManagedRoleViewModel>>() ?? new();
        return (users, roles);
    }

    private async Task<IActionResult> ApiFailure(HttpResponseMessage response, string fallback)
    {
        TempData["ErrorMessage"] = await ReadApiError(response, fallback);
        return View("Index", new AccountManagementIndexViewModel());
    }

    private static async Task<string> ReadApiError(HttpResponseMessage response, string fallback)
    {
        try
        {
            var body = await response.Content.ReadFromJsonAsync<ApiError>();
            return body?.Message ?? fallback + $" (HTTP {(int)response.StatusCode})";
        }
        catch { return fallback + $" (HTTP {(int)response.StatusCode})"; }
    }

    private sealed class ApiError { public string? Message { get; set; } }
}
