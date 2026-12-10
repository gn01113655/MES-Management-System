using Microsoft.AspNetCore.Authorization;
using MES.API.Data;
using MES.API.DTOs;
using MES.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MES.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly MESDbContext _db;
    private readonly IPasswordHasher<SystemUser> _hasher;
    private readonly IConfiguration _configuration;

    public AuthController(MESDbContext db, IPasswordHasher<SystemUser> hasher, IConfiguration configuration)
    { _db = db; _hasher = hasher; _configuration = configuration; }

    [AllowAnonymous]
    [HttpGet("setup-status")]
    public async Task<IActionResult> SetupStatus()
        => Ok(new { needsInitialSetup = !await _db.SystemUsers.AnyAsync() });

    [AllowAnonymous]
    [HttpPost("bootstrap")]
    public async Task<IActionResult> Bootstrap([FromBody] BootstrapRequest request)
    {
        if (await _db.SystemUsers.AnyAsync()) return Conflict(new { message = "系統管理員已建立，不能再次執行首次設定。" });
        var userName = (request.UserName ?? string.Empty).Trim();
        var displayName = (request.DisplayName ?? string.Empty).Trim();
        if (userName.Length < 3 || userName.Length > 50) return BadRequest(new { message = "帳號長度須為 3 至 50 個字元。" });
        if (displayName.Length == 0 || displayName.Length > 100) return BadRequest(new { message = "請輸入有效的顯示名稱。" });
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 12 || request.Password.Length > 128)
            return BadRequest(new { message = "初始管理員密碼至少需要 12 個字元，最多 128 個字元。" });

        await using var tx = await _db.Database.BeginTransactionAsync();
        if (await _db.SystemUsers.AnyAsync()) return Conflict(new { message = "系統管理員已建立，請改由登入頁面登入。" });
        var user = new SystemUser { UserName = userName, DisplayName = displayName, IsActive = true, CreatedAt = DateTime.Now };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        _db.SystemUsers.Add(user);
        await _db.SaveChangesAsync();
        var adminRole = await _db.SystemRoles.SingleAsync(x => x.RoleCode == "Admin");
        _db.SystemUserRoles.Add(new SystemUserRole { UserId = user.Id, RoleId = adminRole.Id, CreatedAt = DateTime.Now });
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { message = "初始管理員建立成功，請使用新帳號登入。" });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var userName = (request.UserName ?? string.Empty).Trim();
        var user = await _db.SystemUsers.SingleOrDefaultAsync(x => x.UserName == userName);

        if (user == null || !user.IsActive)
        {
            _db.SystemAuditLogs.Add(new SystemAuditLog
            {
                UserId = null, UserName = userName, Action = "LoginFailed",
                EntityName = "SystemUsers", EntityId = null, Details = "登入失敗",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(), CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Unauthorized(new { message = "帳號或密碼錯誤，或帳號已停用。" });
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password ?? string.Empty);
        if (result == PasswordVerificationResult.Failed)
        {
            _db.SystemAuditLogs.Add(new SystemAuditLog
            {
                UserId = user.Id, UserName = user.UserName, Action = "LoginFailed",
                EntityName = "SystemUsers", EntityId = user.Id.ToString(), Details = "登入失敗",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(), CreatedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
            return Unauthorized(new { message = "帳號或密碼錯誤，或帳號已停用。" });
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = _hasher.HashPassword(user, request.Password!);

        user.LastLoginAt = DateTime.Now;
        _db.SystemAuditLogs.Add(new SystemAuditLog
        {
            UserId = user.Id, UserName = user.UserName, Action = "Login",
            EntityName = "SystemUsers", EntityId = user.Id.ToString(),
            Details = "使用者登入成功", IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();

        var roles = await (
            from ur in _db.SystemUserRoles
            join r in _db.SystemRoles on ur.RoleId equals r.Id
            where ur.UserId == user.Id
            select r.RoleCode
        ).ToArrayAsync();

        var permissions = await (
            from ur in _db.SystemUserRoles
            join rp in _db.SystemRolePermissions on ur.RoleId equals rp.RoleId
            join permission in _db.SystemPermissions on rp.PermissionId equals permission.Id
            where ur.UserId == user.Id
            select permission.PermissionCode
        ).Distinct().ToArrayAsync();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName),
            new("DisplayName", user.DisplayName),
            new("token_version", user.TokenVersion.ToString())
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(code => new Claim("permission", code)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(8);
        var token = new JwtSecurityToken(
            _configuration["Jwt:Issuer"], _configuration["Jwt:Audience"],
            claims, expires: expires, signingCredentials: credentials);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new AuthUserResponse
        {
            UserId = user.Id,
            UserName = user.UserName,
            DisplayName = user.DisplayName,
            Roles = roles,
            Permissions = permissions,
            AccessToken = accessToken
        });
    }
}
