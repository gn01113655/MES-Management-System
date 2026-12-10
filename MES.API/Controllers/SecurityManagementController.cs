using MES.API.Data;
using MES.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace MES.API.Controllers;

[ApiController]
[Route("api/security")]
[Authorize(Roles = "Admin")]
public class SecurityManagementController : ControllerBase
{
    private readonly MESDbContext _db;
    private readonly IPasswordHasher<SystemUser> _hasher;

    public SecurityManagementController(MESDbContext db, IPasswordHasher<SystemUser> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    [Authorize(Policy = "Roles.Manage")]
    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles() => Ok(await _db.SystemRoles
        .OrderBy(x => x.Id)
        .Select(x => new { x.Id, x.RoleCode, x.RoleName, x.Description, x.IsSystem,
            PermissionCount = _db.SystemRolePermissions.Count(p => p.RoleId == x.Id) })
        .ToListAsync());

    [Authorize(Policy = "Roles.Manage")]
    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] CreateSystemRoleRequest request)
    {
        var roleCode = (request.RoleCode ?? string.Empty).Trim().ToUpperInvariant();
        var roleName = (request.RoleName ?? string.Empty).Trim();
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

        if (roleCode.Length < 2 || roleCode.Length > 50 ||
            !System.Text.RegularExpressions.Regex.IsMatch(roleCode, "^[A-Z][A-Z0-9_-]*$"))
            return BadRequest(new { message = "角色代碼須為 2 至 50 個字元，且以英文字母開頭，只能包含英文字母、數字、底線或連字號。" });
        if (roleName.Length == 0 || roleName.Length > 100)
            return BadRequest(new { message = "角色名稱不可空白，且不可超過 100 個字元。" });
        if (description?.Length > 500)
            return BadRequest(new { message = "角色描述不可超過 500 個字元。" });
        if (roleCode == "ADMIN")
            return BadRequest(new { message = "Admin 為系統保留角色代碼，不可建立。" });
        if (await _db.SystemRoles.AnyAsync(x => x.RoleCode == roleCode))
            return Conflict(new { message = "此角色代碼已存在。" });

        var role = new SystemRole
        {
            RoleCode = roleCode,
            RoleName = roleName,
            Description = description,
            IsSystem = false
        };
        _db.SystemRoles.Add(role);
        await _db.SaveChangesAsync();
        await WriteAuditAsync("CreateRole", "SystemRoles", role.Id.ToString(), $"建立自訂角色 {role.RoleCode}");
        return Ok(new
        {
            message = "角色建立成功。", role.Id, role.RoleCode, role.RoleName,
            role.Description, role.IsSystem, permissionCount = 0
        });
    }

    [Authorize(Policy = "Roles.Manage")]
    [HttpPut("roles/{roleId:int}")]
    public async Task<IActionResult> UpdateRole(int roleId, [FromBody] UpdateSystemRoleRequest request)
    {
        var role = await _db.SystemRoles.SingleOrDefaultAsync(x => x.Id == roleId);
        if (role == null) return NotFound(new { message = "找不到指定角色。" });
        if (role.IsSystem || role.RoleCode == "Admin")
            return BadRequest(new { message = "系統角色不可透過此 API 修改。" });

        var roleName = (request.RoleName ?? string.Empty).Trim();
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        if (roleName.Length == 0 || roleName.Length > 100)
            return BadRequest(new { message = "角色名稱不可空白，且不可超過 100 個字元。" });
        if (description?.Length > 500)
            return BadRequest(new { message = "角色描述不可超過 500 個字元。" });

        role.RoleName = roleName;
        role.Description = description;
        await _db.SaveChangesAsync();
        await WriteAuditAsync("UpdateRole", "SystemRoles", role.Id.ToString(), $"修改自訂角色 {role.RoleCode}");
        return Ok(new { message = "角色更新成功。" });
    }

    [Authorize(Policy = "Roles.Manage")]
    [HttpDelete("roles/{roleId:int}")]
    public async Task<IActionResult> DeleteRole(int roleId)
    {
        var role = await _db.SystemRoles.SingleOrDefaultAsync(x => x.Id == roleId);
        if (role == null) return NotFound(new { message = "找不到指定角色。" });
        if (role.IsSystem || role.RoleCode == "Admin")
            return BadRequest(new { message = "系統角色不可刪除。" });
        if (await _db.SystemUserRoles.AnyAsync(x => x.RoleId == roleId))
            return Conflict(new { message = "此角色仍指派給使用者，請先移除所有使用者的角色指派。" });

        await using var tx = await _db.Database.BeginTransactionAsync();
        var permissions = await _db.SystemRolePermissions.Where(x => x.RoleId == roleId).ToListAsync();
        _db.SystemRolePermissions.RemoveRange(permissions);
        _db.SystemRoles.Remove(role);
        await _db.SaveChangesAsync();
        await WriteAuditAsync("DeleteRole", "SystemRoles", role.Id.ToString(), $"刪除自訂角色 {role.RoleCode}");
        await tx.CommitAsync();
        return Ok(new { message = "角色刪除成功。" });
    }

    [Authorize(Policy = "Permissions.Manage")]
    [HttpGet("permissions")]
    public async Task<IActionResult> GetPermissions() => Ok(await _db.SystemPermissions
        .OrderBy(x => x.ModuleCode).ThenBy(x => x.PermissionCode)
        .Select(x => new { x.Id, x.ModuleCode, x.PermissionCode, x.PermissionName, x.Description })
        .ToListAsync());

    [Authorize(Policy = "Permissions.Manage")]
    [HttpGet("roles/{roleId:int}/permissions")]
    public async Task<IActionResult> GetRolePermissions(int roleId)
    {
        if (!await _db.SystemRoles.AnyAsync(x => x.Id == roleId)) return NotFound(new { message = "找不到指定角色。" });
        var ids = await _db.SystemRolePermissions.Where(x => x.RoleId == roleId).Select(x => x.PermissionId).ToListAsync();
        return Ok(ids);
    }

    [Authorize(Policy = "Permissions.Manage")]
    [HttpPut("roles/{roleId:int}/permissions")]
    public async Task<IActionResult> SetRolePermissions(int roleId, [FromBody] SetRolePermissionsRequest request)
    {
        var role = await _db.SystemRoles.SingleOrDefaultAsync(x => x.Id == roleId);
        if (role == null) return NotFound(new { message = "找不到指定角色。" });
        if (role.IsSystem || role.RoleCode == "Admin")
            return BadRequest(new { message = "系統角色權限不可透過此 API 修改，請建立自訂角色後設定權限。" });
        var requested = (request.PermissionIds ?? new()).Distinct().ToList();
        var validIds = await _db.SystemPermissions.Where(x => requested.Contains(x.Id)).Select(x => x.Id).ToListAsync();
        if (validIds.Count != requested.Count) return BadRequest(new { message = "包含不存在的權限編號。" });

        await using var tx = await _db.Database.BeginTransactionAsync();
        var current = await _db.SystemRolePermissions.Where(x => x.RoleId == roleId).ToListAsync();
        _db.SystemRolePermissions.RemoveRange(current);
        foreach (var permissionId in requested)
            _db.SystemRolePermissions.Add(new SystemRolePermission { RoleId = roleId, PermissionId = permissionId, GrantedAt = DateTime.Now });
        await _db.SaveChangesAsync();
        await WriteAuditAsync("UpdateRolePermissions", "SystemRoles", roleId.ToString(), $"更新角色 {role.RoleCode} 權限，共 {requested.Count} 項");
        await tx.CommitAsync();
        return Ok(new { message = "角色權限更新成功。", count = requested.Count });
    }

    [Authorize(Policy = "Users.Manage")]
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateSystemUserRequest request)
    {
        var userName = (request.UserName ?? string.Empty).Trim();
        var displayName = (request.DisplayName ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;

        if (userName.Length < 3 || userName.Length > 50)
            return BadRequest(new { message = "帳號長度須為 3 至 50 個字元。" });
        if (displayName.Length == 0 || displayName.Length > 100)
            return BadRequest(new { message = "請輸入有效的顯示名稱。" });
        if (password.Length < 12 || password.Length > 128)
            return BadRequest(new { message = "密碼長度須為 12 至 128 個字元。" });
        if (await _db.SystemUsers.AnyAsync(x => x.UserName == userName))
            return Conflict(new { message = "此帳號已存在。" });

        var roleIds = (request.RoleIds ?? new()).Distinct().ToList();
        if (roleIds.Count == 0)
            return BadRequest(new { message = "請至少指派一個角色。" });

        var selectedRoles = await _db.SystemRoles
            .Where(x => roleIds.Contains(x.Id))
            .Select(x => new { x.Id, x.RoleCode })
            .ToListAsync();
        if (selectedRoles.Count != roleIds.Count)
            return BadRequest(new { message = "包含不存在的角色編號。" });
        if (selectedRoles.Any(x => x.RoleCode == "Admin"))
            return BadRequest(new { message = "一般使用者建立功能不可指派 Admin 角色。" });

        await using var tx = await _db.Database.BeginTransactionAsync();
        var user = new SystemUser
        {
            UserName = userName,
            DisplayName = displayName,
            IsActive = true,
            CreatedAt = DateTime.Now
        };
        user.PasswordHash = _hasher.HashPassword(user, password);
        _db.SystemUsers.Add(user);
        await _db.SaveChangesAsync();

        foreach (var roleId in roleIds)
        {
            _db.SystemUserRoles.Add(new SystemUserRole
            {
                UserId = user.Id,
                RoleId = roleId,
                CreatedAt = DateTime.Now
            });
        }
        await _db.SaveChangesAsync();
        await WriteAuditAsync("CreateUser", "SystemUsers", user.Id.ToString(),
            $"建立使用者 {user.UserName}，角色：{string.Join(",", selectedRoles.Select(x => x.RoleCode))}");
        await tx.CommitAsync();

        return Ok(new
        {
            message = "使用者建立成功。",
            userId = user.Id,
            userName = user.UserName,
            displayName = user.DisplayName,
            isActive = user.IsActive,
            roles = selectedRoles.Select(x => x.RoleCode).ToArray()
        });
    }

    [Authorize(Policy = "Users.Manage")]
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _db.SystemUsers.OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.UserName, x.DisplayName, x.IsActive, x.CreatedAt, x.LastLoginAt,
            Roles = _db.SystemUserRoles.Where(ur => ur.UserId == x.Id)
                .Join(_db.SystemRoles, ur => ur.RoleId, r => r.Id, (ur, r) => r.RoleCode).ToArray()
        }).ToListAsync();
        return Ok(users);
    }

    [Authorize(Policy = "Users.Manage")]
    [HttpPut("users/{userId:int}")]
    public async Task<IActionResult> UpdateUser(int userId, [FromBody] UpdateSystemUserRequest request)
    {
        var user = await _db.SystemUsers.SingleOrDefaultAsync(x => x.Id == userId);
        if (user == null) return NotFound(new { message = "找不到指定使用者。" });
        var displayName = (request.DisplayName ?? string.Empty).Trim();
        if (displayName.Length == 0 || displayName.Length > 100)
            return BadRequest(new { message = "顯示名稱不可空白，且不可超過 100 個字元。" });

        user.DisplayName = displayName;
        await _db.SaveChangesAsync();
        await WriteAuditAsync("UpdateUser", "SystemUsers", user.Id.ToString(), $"修改使用者 {user.UserName} 顯示名稱");
        return Ok(new { message = "使用者資料更新成功。" });
    }

    [Authorize(Policy = "Users.Manage")]
    [HttpPut("users/{userId:int}/password")]
    public async Task<IActionResult> ResetUserPassword(int userId, [FromBody] ResetSystemUserPasswordRequest request)
    {
        var user = await _db.SystemUsers.SingleOrDefaultAsync(x => x.Id == userId);
        if (user == null) return NotFound(new { message = "找不到指定使用者。" });
        var password = request.NewPassword ?? string.Empty;
        if (password.Length < 12 || password.Length > 128)
            return BadRequest(new { message = "新密碼長度須為 12 至 128 個字元。" });

        user.PasswordHash = _hasher.HashPassword(user, password);
        user.TokenVersion++;
        await _db.SaveChangesAsync();
        await WriteAuditAsync("ResetUserPassword", "SystemUsers", user.Id.ToString(), $"管理員重設使用者 {user.UserName} 密碼");
        return Ok(new { message = "使用者密碼重設成功。" });
    }

    [Authorize(Policy = "Users.Manage")]
    [HttpPut("users/{userId:int}/roles")]
    public async Task<IActionResult> SetUserRoles(int userId, [FromBody] SetUserRolesRequest request)
    {
        var user = await _db.SystemUsers.SingleOrDefaultAsync(x => x.Id == userId);
        if (user == null) return NotFound(new { message = "找不到指定使用者。" });
        var roleIds = (request.RoleIds ?? new()).Distinct().ToList();
        var valid = await _db.SystemRoles.Where(x => roleIds.Contains(x.Id)).Select(x => x.Id).ToListAsync();
        if (valid.Count != roleIds.Count) return BadRequest(new { message = "包含不存在的角色編號。" });
        if (await _db.SystemRoles.AnyAsync(x => roleIds.Contains(x.Id) && x.RoleCode == "Admin"))
            return BadRequest(new { message = "一般帳號角色指派不可包含 Admin。" });
        var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        var keepsAdminRole = await _db.SystemRoles.AnyAsync(r => roleIds.Contains(r.Id) && r.RoleCode == "Admin");
        if (currentUserId == userId && !keepsAdminRole)
            return BadRequest(new { message = "不可移除目前登入管理員自己的 Admin 角色。" });

        await using var tx = await _db.Database.BeginTransactionAsync();
        _db.SystemUserRoles.RemoveRange(await _db.SystemUserRoles.Where(x => x.UserId == userId).ToListAsync());
        foreach (var roleId in roleIds) _db.SystemUserRoles.Add(new SystemUserRole { UserId = userId, RoleId = roleId, CreatedAt = DateTime.Now });
        user.TokenVersion++;
        await _db.SaveChangesAsync();
        await WriteAuditAsync("AssignUserRoles", "SystemUsers", userId.ToString(), $"使用者 {user.UserName} 角色更新");
        await tx.CommitAsync();
        return Ok(new { message = "使用者角色更新成功。" });
    }

    [Authorize(Policy = "Users.Manage")]
    [HttpPut("users/{userId:int}/status")]
    public async Task<IActionResult> SetUserStatus(int userId, [FromBody] SetUserStatusRequest request)
    {
        var user = await _db.SystemUsers.SingleOrDefaultAsync(x => x.Id == userId);
        if (user == null) return NotFound(new { message = "找不到指定使用者。" });
        var currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        if (currentUserId == userId && !request.IsActive) return BadRequest(new { message = "不可停用目前登入中的管理員帳號。" });
        if (user.IsActive != request.IsActive)
        {
            user.IsActive = request.IsActive;
            user.TokenVersion++;
        }
        await _db.SaveChangesAsync();
        await WriteAuditAsync("UpdateUserStatus", "SystemUsers", userId.ToString(), $"帳號 {user.UserName} 狀態：{(request.IsActive ? "啟用" : "停用")}");
        return Ok(new { message = "使用者狀態更新成功。" });
    }

    /// <summary>
    /// 查詢系統稽核紀錄。僅 Admin 可存取。
    /// startDate / endDate 使用 yyyy-MM-dd；endDate 包含當天。
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int? userId,
        [FromQuery] string? action,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1)
            return BadRequest(new { message = "page 必須大於或等於 1。" });

        if (pageSize < 1 || pageSize > 100)
            return BadRequest(new { message = "pageSize 必須介於 1 至 100。" });

        if (page > int.MaxValue / pageSize)
            return BadRequest(new { message = "page 超出可查詢範圍。" });

        if (startDate.HasValue && endDate.HasValue &&
            startDate.Value.Date > endDate.Value.Date)
        {
            return BadRequest(new { message = "startDate 不可晚於 endDate。" });
        }

        IQueryable<SystemAuditLog> query = _db.SystemAuditLogs.AsNoTracking();

        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(action))
        {
            var actionFilter = action.Trim();
            query = query.Where(x => x.Action == actionFilter);
        }

        if (startDate.HasValue)
        {
            var start = startDate.Value.Date;
            query = query.Where(x => x.CreatedAt >= start);
        }

        if (endDate.HasValue)
        {
            // endDate 採包含當天的日期區間，使用隔日以前避免時間精度問題。
            var endExclusive = endDate.Value.Date.AddDays(1);
            query = query.Where(x => x.CreatedAt < endExclusive);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.UserId,
                x.UserName,
                x.Action,
                x.EntityName,
                x.EntityId,
                x.Details,
                x.IpAddress,
                x.CreatedAt
            })
            .ToListAsync();

        return Ok(new
        {
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            items
        });
    }

    private async Task WriteAuditAsync(string action, string entity, string entityId, string details)
    {
        int? userId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
        _db.SystemAuditLogs.Add(new SystemAuditLog
        {
            UserId = userId, UserName = User.Identity?.Name, Action = action,
            EntityName = entity, EntityId = entityId, Details = details,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(), CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();
    }
}

public class SetRolePermissionsRequest { public List<int>? PermissionIds { get; set; } }
public class SetUserRolesRequest { public List<int>? RoleIds { get; set; } }
public class SetUserStatusRequest { public bool IsActive { get; set; } }

public class CreateSystemUserRequest
{
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<int>? RoleIds { get; set; }
}

public class CreateSystemRoleRequest
{
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateSystemRoleRequest
{
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateSystemUserRequest
{
    public string DisplayName { get; set; } = string.Empty;
}

public class ResetSystemUserPasswordRequest
{
    public string NewPassword { get; set; } = string.Empty;
}
