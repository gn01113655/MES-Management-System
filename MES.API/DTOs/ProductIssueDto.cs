using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class ProductIssueDto
    {
        [Required]
        public string ProductCode { get; set; }

        [Range(1, 1000000)]
        public int IssueQuantity { get; set; }
    }
}