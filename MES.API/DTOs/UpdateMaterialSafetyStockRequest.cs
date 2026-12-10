using System.ComponentModel.DataAnnotations;

namespace MES.API.DTOs
{
    public class UpdateMaterialSafetyStockRequest
    {
        [Range(typeof(decimal), "0", "999999999999999.999")]
        public decimal SafetyStock { get; set; }
    }
}
