namespace MES.Web.Models;
public class MaterialStockDto
{
    public int Id { get; set; }
    public string MaterialCode { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal SafetyStock { get; set; }
    public DateTime UpdatedAt { get; set; }
    public MaterialDto? Material { get; set; }
}
