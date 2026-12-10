using MES.Web.Models;

namespace MES.Web.ViewModels
{
    public class ProductSearchViewModel
    {
        // 搜尋條件
        public string? ProductCode { get; set; }

        public string? ProductName { get; set; }

        // 商品清單
        public List<ProductDto> Products { get; set; }
            = new List<ProductDto>();

        // 目前頁碼
        public int CurrentPage { get; set; } = 1;

        // 每頁顯示筆數
        public int PageSize { get; set; } = 10;

        // 總資料筆數
        public int TotalCount { get; set; }
    }
}