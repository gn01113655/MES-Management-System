using System.ComponentModel.DataAnnotations;

namespace MES.Web.Models.DTOs
{
    public class ProductIssueDto
    {
        [Required(ErrorMessage = "請選擇產品代碼")]
        public string ProductCode { get; set; } = string.Empty;

        [Range(1, 1000000, ErrorMessage = "出庫數量必須介於 1 至 1000000")]
        public int IssueQuantity { get; set; }
    }
}