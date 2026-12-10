using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class MaterialDto
{
    [Required(ErrorMessage = "物料編號不可空白")]
    [StringLength(30)]
    public string MaterialCode { get; set; } = "";
    [Required(ErrorMessage = "物料名稱不可空白")]
    [StringLength(100)]
    public string MaterialName { get; set; } = "";
    [StringLength(200)]
    public string? Specification { get; set; }
    [Required(ErrorMessage = "請選擇計量單位")]
    [StringLength(20)]
    public string Unit { get; set; } = "";
    [Required(ErrorMessage = "請選擇物料類型")]
    [StringLength(30)]
    public string MaterialType { get; set; } = "RawMaterial";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
