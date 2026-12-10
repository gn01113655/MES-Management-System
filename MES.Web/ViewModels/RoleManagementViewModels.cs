namespace MES.Web.ViewModels;

public class RoleManagementIndexViewModel
{
    public List<ManagedRoleViewModel> Roles { get; set; } = new();
}

public class CreateManagedRoleViewModel
{
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class EditManagedRoleViewModel
{
    public int Id { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ManagedPermissionViewModel
{
    public int Id { get; set; }
    public string ModuleCode { get; set; } = string.Empty;
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class RolePermissionsViewModel
{
    public int RoleId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public List<int> SelectedPermissionIds { get; set; } = new();
    public List<ManagedPermissionViewModel> Permissions { get; set; } = new();
}
