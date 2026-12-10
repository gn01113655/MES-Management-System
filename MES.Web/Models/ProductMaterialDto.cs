namespace MES.Web.Models;
public class ProductMaterialDto
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = "";
    public string MaterialCode { get; set; } = "";
    public decimal RequiredQuantity { get; set; }
    public ProductDto? Product { get; set; }
    public MaterialDto? Material { get; set; }
}
