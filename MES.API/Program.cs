using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using MES.API.Data;
using MES.API.Middleware;
using MES.API.Repositories;
using MES.API.Repositories.Interfaces;
using MES.API.Services;
using MES.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 設定 Serilog日誌
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .WriteTo.Console()
        .WriteTo.File(
            "Logs/mes-api-.log",
            rollingInterval: RollingInterval.Day
        );
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddAuthorization(options =>
{
    // Phase 6-3-1：預設所有 API 都必須先通過 JWT 身分驗證。
    // 公開端點（例如登入、首次設定）需在 Action 上明確標示 [AllowAnonymous]。
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // Phase 6-3-2：完整建立資料庫中 35 項權限代碼對應的 Authorization Policy。
    options.AddPolicy("Dashboard.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Dashboard.View"));
    options.AddPolicy("Products.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.View"));
    options.AddPolicy("Products.Create", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.Create"));
    options.AddPolicy("Products.Update", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.Update"));
    options.AddPolicy("Products.Delete", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Products.Delete"));
    options.AddPolicy("BOM.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "BOM.View"));
    options.AddPolicy("BOM.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "BOM.Manage"));
    options.AddPolicy("WorkOrders.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.View"));
    options.AddPolicy("WorkOrders.Create", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.Create"));
    options.AddPolicy("WorkOrders.Update", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.Update"));
    options.AddPolicy("WorkOrders.Cancel", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "WorkOrders.Cancel"));
    options.AddPolicy("Production.Dispatch", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Dispatch"));
    options.AddPolicy("Production.Start", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Start"));
    options.AddPolicy("Production.Report", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Report"));
    options.AddPolicy("Production.Complete", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Production.Complete"));
    options.AddPolicy("Quality.Inspect", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Inspect"));
    options.AddPolicy("Quality.Specification.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Specification.Manage"));
    options.AddPolicy("Quality.Abnormality.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Abnormality.View"));
    options.AddPolicy("Quality.Abnormality.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Quality.Abnormality.Manage"));
    options.AddPolicy("Equipment.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.View"));
    options.AddPolicy("Equipment.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.Manage"));
    options.AddPolicy("Equipment.Fault.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.Fault.Manage"));
    options.AddPolicy("Equipment.Maintenance.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Equipment.Maintenance.Manage"));
    options.AddPolicy("Materials.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Materials.View"));
    options.AddPolicy("Materials.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Materials.Manage"));
    options.AddPolicy("Materials.Transactions.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Materials.Transactions.Manage"));
    options.AddPolicy("Processes.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Processes.Manage"));
    options.AddPolicy("Reports.Production.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Production.View"));
    options.AddPolicy("Reports.Quality.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Quality.View"));
    options.AddPolicy("Reports.Equipment.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Equipment.View"));
    options.AddPolicy("Reports.Inventory.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.Inventory.View"));
    options.AddPolicy("Reports.WorkOrder.View", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Reports.WorkOrder.View"));
    options.AddPolicy("Users.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Users.Manage"));
    options.AddPolicy("Roles.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Roles.Manage"));
    options.AddPolicy("Permissions.Manage", policy =>
        policy.RequireAuthenticatedUser().RequireClaim("permission", "Permissions.Manage"));
});
// JWT 機密與識別設定由 ASP.NET Core Configuration 載入。
// 正式環境請使用環境變數：Jwt__Key、Jwt__Issuer、Jwt__Audience。
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey))
    throw new InvalidOperationException("Missing Jwt:Key configuration.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Jwt:Key must contain at least 32 UTF-8 bytes.");

if (string.IsNullOrWhiteSpace(jwtIssuer))
    throw new InvalidOperationException("Missing Jwt:Issuer configuration.");

if (string.IsNullOrWhiteSpace(jwtAudience))
    throw new InvalidOperationException("Missing Jwt:Audience configuration.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };

        // 每次驗證 JWT 都檢查帳號狀態與 TokenVersion，確保舊 Token 無法復活。
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdValue = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var tokenVersionValue = context.Principal?.FindFirst("token_version")?.Value;

                if (!int.TryParse(userIdValue, out var userId) ||
                    !int.TryParse(tokenVersionValue, out var tokenVersion))
                {
                    context.Fail("Token 缺少有效的使用者識別或版本資訊。");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<MESDbContext>();
                var account = await db.SystemUsers
                    .AsNoTracking()
                    .Where(user => user.Id == userId)
                    .Select(user => new { user.IsActive, user.TokenVersion })
                    .SingleOrDefaultAsync(context.HttpContext.RequestAborted);

                if (account == null || !account.IsActive || account.TokenVersion != tokenVersion)
                {
                    context.Fail("帳號不存在、已停用或 Token 已失效。");
                }
            }
        };
    });
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.IPasswordHasher<MES.API.Models.SystemUser>, Microsoft.AspNetCore.Identity.PasswordHasher<MES.API.Models.SystemUser>>();

//加入ProductService
//builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<IProductService, ProductService>();
//增加儲存庫介面和介面方法
builder.Services.AddScoped<IProductRepository, ProductRepository>();
//增加庫存異動介面和方法
builder.Services.AddScoped<IStockTransactionRepository,StockTransactionRepository>();
//增加交易檢查控制
builder.Services.AddScoped<IStockTransactionService,StockTransactionService>();
//增加Key值確認
builder.Services.AddScoped<IIdempotencyRepository,
    IdempotencyRepository>();
// 生產管理 Repository
builder.Services.AddScoped<IProductionRepository, ProductionRepository>();

// 生產管理 Service
builder.Services.AddScoped<IProductionService, ProductionService>();

// Dashboard 儀表板 Service
builder.Services.AddScoped<IDashboardService, DashboardService>();

// 工單管理
builder.Services.AddScoped<WorkOrderService>();
builder.Services.AddScoped<ProcessManagementService>();
builder.Services.AddScoped<WorkOrderDispatchService>();
builder.Services.AddScoped<EquipmentAnalysisService>();
builder.Services.AddScoped<ReportingService>();
builder.Services.AddScoped<QualityAnalysisService>();
builder.Services.AddScoped<InventoryAnalysisService>();
builder.Services.AddScoped<ProductionReportingService>();
builder.Services.AddScoped<WorkOrderAnalysisService>();

// Material Repository
builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();

// Material Service
builder.Services.AddScoped<IMaterialService, MaterialService>();

// BOM 管理
builder.Services.AddScoped<IProductMaterialRepository, ProductMaterialRepository>();
builder.Services.AddScoped<IProductMaterialService, ProductMaterialService>();

// 物料庫存查詢與安全庫存
builder.Services.AddScoped<IMaterialStockRepository, MaterialStockRepository>();
builder.Services.AddScoped<IMaterialStockService, MaterialStockService>();

// 物料入庫、出庫、盤點調整及異動歷史
builder.Services.AddScoped<IMaterialTransactionRepository, MaterialTransactionRepository>();
builder.Services.AddScoped<IMaterialTransactionService, MaterialTransactionService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "MES.API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "請輸入 JWT Token"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// SQL Server 連線字串由設定提供；正式環境建議使用 ConnectionStrings__MESConnection 環境變數。
var mesConnectionString = builder.Configuration.GetConnectionString("MESConnection");
if (string.IsNullOrWhiteSpace(mesConnectionString))
{
    throw new InvalidOperationException(
        "Missing ConnectionStrings:MESConnection configuration.");
}

builder.Services.AddDbContext<MESDbContext>(options =>
    options.UseSqlServer(mesConnectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.

// 全域例外處理
app.UseMiddleware<ExceptionMiddleware>();



    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
