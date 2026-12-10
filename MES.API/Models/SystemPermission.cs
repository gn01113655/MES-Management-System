namespace MES.API.Models;

public class SystemPermission
{
    public int Id { get; set; }
    public string ModuleCode { get; set; } = string.Empty;
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
