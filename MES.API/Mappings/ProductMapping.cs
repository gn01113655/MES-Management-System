using MES.API.Models;
using MES.API.DTOs;

namespace MES.API.Mappings
{
    //靜態類別
    public static class ProductMapping
    {
        //類別之下的方法ToResponseDto
        public static ProductResponseDto ToResponseDto(Product product)
        {
            return new ProductResponseDto
            {
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                StockQuantity = product.StockQuantity,
                RowVersion = product.RowVersion
            };
        }
    }
}