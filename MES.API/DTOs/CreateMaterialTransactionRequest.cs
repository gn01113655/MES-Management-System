using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class CreateMaterialTransactionRequest
    {
        [Required]
        [MaxLength(30)]
        public string MaterialCode { get; set; } = null!;

        // IN、OUT、ADJUST
        [Required]
        [MaxLength(20)]
        public string TransactionType { get; set; } = null!;

        // IN / OUT：必須為正數。
        // ADJUST：可正可負，代表盤點差額。
        public decimal Quantity { get; set; }

        [MaxLength(200)]
        public string? Remark { get; set; }
    }
}
