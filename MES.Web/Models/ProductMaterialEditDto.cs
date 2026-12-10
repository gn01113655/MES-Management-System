using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class ProductMaterialEditDto
{
    [Required(ErrorMessage = "請選擇產品")]
    public string ProductCode { get; set; } = "";
    [Required(ErrorMessage = "請選擇物料")]
    public string MaterialCode { get; set; } = "";
    [Range(typeof(decimal), "0.001", "999999999999999.999", ErrorMessage = "每單位用量必須大於 0")]
    public decimal RequiredQuantity { get; set; } = 1;
    public int? Id { get; set; }
}
