using System.ComponentModel.DataAnnotations;

namespace MES.API.Models
{
    public class IdempotencyRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Key { get; set; }

        [Required]
        public string ProductCode { get; set; }

        [Required]
        public int IssueQuantity { get; set; }

        public string ResponseData { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}