using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MES.Web.Controllers;

[AllowAnonymous]
public class AuthController : Controller
{
    private readonly IHttpClientFactory _factory;
    public AuthController(IHttpClientFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        ViewBag.NeedsSetup = await NeedsSetupAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string userName, string password, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        ViewBag.NeedsSetup = await NeedsSetupAsync();
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
        { ViewBag.Error = "請輸入帳號及密碼。"; return View(); }
        try
        {
            var client = _factory.CreateClient("MES_API");
            using var response = await client.PostAsJsonAsync("api/auth/login", new { userName, password });
            if (!response.IsSuccessStatusCode) { ViewBag.Error = "帳號或密碼錯誤，或帳號已停用。"; return View(); }
            var data = await response.Content.ReadFromJsonAsync<AuthResponse>();
            if (data == null) { ViewBag.Error = "登入服務回應無效。"; return View(); }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, data.UserId.ToString()),
                new(ClaimTypes.Name, data.UserName),
                new("DisplayName", data.DisplayName),
                new("AccessToken", data.AccessToken)
            };
            claims.AddRange((data.Roles ?? Array.Empty<string>())
                .Where(role => !string.IsNullOrWhiteSpace(role))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(role => new Claim(ClaimTypes.Role, role)));
            claims.AddRange((data.Permissions ?? Array.Empty<string>())
                .Where(permission => !string.IsNullOrWhiteSpace(permission))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(permission => new Claim("permission", permission)));

            var identity = new ClaimsIdentity(claims, "MES.Cookie");
            await HttpContext.SignInAsync("MES.Cookie", new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false, AllowRefresh = true });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home")!;
        }
        catch { ViewBag.Error = "目前無法連線至 MES API，請確認 API 已啟動。"; return View(); }
    }

    [HttpGet]
    public async Task<IActionResult> Setup()
    {
        if (!await NeedsSetupAsync()) return RedirectToAction(nameof(Login));
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup(string userName, string displayName, string password, string confirmPassword)
    {
        if (!await NeedsSetupAsync()) return RedirectToAction(nameof(Login));
        if (password != confirmPassword) { ViewBag.Error = "兩次輸入的密碼不一致。"; return View(); }
        try
        {
            var client = _factory.CreateClient("MES_API");
            using var response = await client.PostAsJsonAsync("api/auth/bootstrap", new { userName, displayName, password });
            if (!response.IsSuccessStatusCode)
            { var err = await response.Content.ReadFromJsonAsync<ApiError>(); ViewBag.Error = err?.Message ?? "初始管理員建立失敗。"; return View(); }
            TempData["Success"] = "初始管理員已建立，請登入。";
            return RedirectToAction(nameof(Login));
        }
        catch { ViewBag.Error = "目前無法連線至 MES API，請確認 API 已啟動。"; return View(); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    { await HttpContext.SignOutAsync("MES.Cookie"); return RedirectToAction(nameof(Login)); }

    [HttpGet]
    public IActionResult Denied() => View();

    private async Task<bool> NeedsSetupAsync()
    {
        try { var c = _factory.CreateClient("MES_API"); var s = await c.GetFromJsonAsync<SetupStatus>("api/auth/setup-status"); return s?.NeedsInitialSetup ?? false; }
        catch { return false; }
    }

    private sealed class SetupStatus { public bool NeedsInitialSetup { get; set; } }
    private sealed class ApiError { public string? Message { get; set; } }
    private sealed class AuthResponse
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string[]? Roles { get; set; }
        public string[]? Permissions { get; set; }
        public string AccessToken { get; set; } = "";
    }
}
