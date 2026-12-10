using System.ComponentModel.DataAnnotations;
namespace MES.Web.Models;
public class MaterialSafetyStockDto
{
    [Range(typeof(decimal), "0", "999999999999999.999", ErrorMessage = "安全庫存不可小於 0")]
    public decimal SafetyStock { get; set; }
}
