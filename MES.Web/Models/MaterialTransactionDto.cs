namespace MES.Web.Models;
public class MaterialTransactionDto
{
    public int Id { get; set; }
    public string MaterialCode { get; set; } = "";
    public string TransactionType { get; set; } = "";
    public decimal Quantity { get; set; }
    public DateTime TransactionDate { get; set; }
    public string? Remark { get; set; }
    public string? WorkOrderNo { get; set; }
    public MaterialDto? Material { get; set; }
}
