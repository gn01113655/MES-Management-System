using System.ComponentModel.DataAnnotations;

namespace MES.Web.ViewModels;

public class AccountManagementIndexViewModel
{
    public List<ManagedUserViewModel> Users { get; set; } = new();
    public int CurrentUserId { get; set; }
}

public class ManagedUserViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public string[] Roles { get; set; } = Array.Empty<string>();
}

public class ManagedRoleViewModel
{
    public int Id { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public int PermissionCount { get; set; }
}

public class CreateManagedUserViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<int> RoleIds { get; set; } = new();
    public List<ManagedRoleViewModel> AvailableRoles { get; set; } = new();
}

public class AssignUserRolesViewModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public List<int> SelectedRoleIds { get; set; } = new();
    public List<ManagedRoleViewModel> AvailableRoles { get; set; } = new();
}

public class ResetManagedUserPasswordViewModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入新密碼。"), StringLength(128, MinimumLength = 12, ErrorMessage = "新密碼長度須為 12 至 128 個字元。"), DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "請再次輸入新密碼。"), DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "兩次輸入的密碼不一致。")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
