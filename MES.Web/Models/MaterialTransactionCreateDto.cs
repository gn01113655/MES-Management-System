using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class MaterialTransactionCreateDto
{
    [Required(ErrorMessage = "請選擇物料")]
    public string MaterialCode { get; set; } = "";
    [Required(ErrorMessage = "請選擇異動類型")]
    public string TransactionType { get; set; } = "IN";
    [Range(typeof(decimal), "-999999999999999.999", "999999999999999.999", ErrorMessage = "異動數量超出範圍")]
    public decimal Quantity { get; set; }
    [StringLength(200)]
    public string? Remark { get; set; }
}
