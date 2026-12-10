using MES.Web.Services;
using MES.Web.Services.Interfaces;
using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// MVC + 全域 Anti-Forgery 防護（Step 3）
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddAuthentication("MES.Cookie")
    .AddCookie("MES.Cookie", options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Denied";
        options.Cookie.Name = "MES.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // 每次讀取 Cookie 時，使用 Cookie 內的 JWT 向 API 驗證帳號狀態與 TokenVersion。
        // /api/security/users 僅 Admin 可讀取：200 代表有效 Admin，403 代表 Token 有效但非 Admin；
        // 401 或其他非預期狀態均採 fail-closed，撤銷 MVC Cookie。
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var accessToken = context.Principal?.FindFirst("AccessToken")?.Value;

                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync("MES.Cookie");
                    return;
                }

                try
                {
                    var factory = context.HttpContext.RequestServices
                        .GetRequiredService<IHttpClientFactory>();
                    using var client = factory.CreateClient("MES_API_AuthValidation");
                    using var request = new HttpRequestMessage(HttpMethod.Get, "api/security/users");
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);

                    using var response = await client.SendAsync(
                        request, context.HttpContext.RequestAborted);

                    if (response.StatusCode != HttpStatusCode.OK &&
                        response.StatusCode != HttpStatusCode.Forbidden)
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync("MES.Cookie");
                    }
                }
                catch
                {
                    // API 無法驗證時採 fail-closed，避免保留未確認有效性的 MVC 登入狀態。
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync("MES.Cookie");
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser().Build();

    // MVC permission policies，代碼與 MES.API 現有政策保持一致
    options.AddPolicy("Dashboard.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Dashboard.View"));
    options.AddPolicy("Products.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.View"));
    options.AddPolicy("Products.Create", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.Create"));
    options.AddPolicy("Products.Update", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.Update"));
    options.AddPolicy("Products.Delete", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.Delete"));
    options.AddPolicy("BOM.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "BOM.View"));
    options.AddPolicy("BOM.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "BOM.Manage"));
    options.AddPolicy("WorkOrders.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.View"));
    options.AddPolicy("WorkOrders.Create", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.Create"));
    options.AddPolicy("WorkOrders.Update", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.Update"));
    options.AddPolicy("WorkOrders.Cancel", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.Cancel"));
    options.AddPolicy("Production.Dispatch", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Dispatch"));
    options.AddPolicy("Production.Start", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Start"));
    options.AddPolicy("Production.Report", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Report"));
    options.AddPolicy("Production.Complete", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Complete"));
    options.AddPolicy("Quality.Inspect", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Inspect"));
    options.AddPolicy("Quality.Specification.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Specification.Manage"));
    options.AddPolicy("Quality.Abnormality.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Abnormality.View"));
    options.AddPolicy("Quality.Abnormality.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Abnormality.Manage"));
    options.AddPolicy("Equipment.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.View"));
    options.AddPolicy("Equipment.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.Manage"));
    options.AddPolicy("Equipment.Fault.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.Fault.Manage"));
    options.AddPolicy("Equipment.Maintenance.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.Maintenance.Manage"));
    options.AddPolicy("Materials.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Materials.View"));
    options.AddPolicy("Materials.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Materials.Manage"));
    options.AddPolicy("Materials.Transactions.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Materials.Transactions.Manage"));
    options.AddPolicy("Processes.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Processes.Manage"));
    options.AddPolicy("Reports.Production.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Production.View"));
    options.AddPolicy("Reports.Quality.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Quality.View"));
    options.AddPolicy("Reports.Equipment.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Equipment.View"));
    options.AddPolicy("Reports.Inventory.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Inventory.View"));
    options.AddPolicy("Reports.WorkOrder.View", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.WorkOrder.View"));
    options.AddPolicy("Users.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Users.Manage"));
    options.AddPolicy("Roles.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Roles.Manage"));
    options.AddPolicy("Permissions.Manage", policy => policy.RequireAuthenticatedUser().RequireClaim("permission", "Permissions.Manage"));
});

// 註冊 JWT Authorization Handler
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<JwtAuthorizationHandler>();

// MES.API URL 外部化（保留 Step 1 設定）
var apiBaseUrl = builder.Configuration["MESApi:BaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl))
{
    if (builder.Environment.IsDevelopment())
        apiBaseUrl = "https://localhost:7077/";
    else
        throw new InvalidOperationException("正式環境必須設定 MESApi:BaseUrl。");
}

if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var apiUri) ||
    (builder.Environment.IsProduction() && apiUri.Scheme != Uri.UriSchemeHttps))
{
    throw new InvalidOperationException("MESApi:BaseUrl 必須是有效的絕對 URL，正式環境必須使用 HTTPS。");
}

// Cookie 驗證專用 HttpClient：不掛 JwtAuthorizationHandler，避免驗證流程循環。
builder.Services.AddHttpClient("MES_API_AuthValidation", client =>
{
    client.BaseAddress = apiUri;
});

// 註冊 MES.API HttpClient，自動附加登入者 JWT
builder.Services.AddHttpClient("MES_API", client =>
{
    client.BaseAddress = apiUri;
})
.AddHttpMessageHandler<JwtAuthorizationHandler>();

// 註冊既有服務
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<StockTransactionService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<MaterialManagementService>();
builder.Services.AddScoped<EquipmentMaintenanceService>();
builder.Services.AddScoped<EquipmentFaultService>();
builder.Services.AddScoped<EquipmentAnalysisService>();
builder.Services.AddScoped<WorkOrderAnalysisService>();
builder.Services.AddScoped<ReportingService>();
builder.Services.AddScoped<ProcessManagementService>();
builder.Services.AddScoped<QualityManagementService>();
builder.Services.AddScoped<QualityAnalysisService>();
builder.Services.AddScoped<InventoryAnalysisService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
