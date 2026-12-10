using MES.Web.Models;
using MES.Web.Models.DTOs;
using System.Net.Http.Json;
using System.Net.Http;

namespace MES.Web.Services
{
    public class ProductService
    {
        //注入 HttpClientFactory
        private readonly IHttpClientFactory _httpClientFactory;
        //建構子注入
        public ProductService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        //從API取得所有產品資料的方法
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("MES_API");

                var products = await client.GetFromJsonAsync<List<ProductDto>>("api/Product");

                return products ?? new List<ProductDto>();
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("MES API 請求逾時，請稍後再試。", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("無法連線至 MES API，請確認 API 是否正常啟動。", ex);
            }
        }

        //新增產品資料的方法
        public async Task<string?> CreateProductAsync(CreateProductDto product)
        {
            var client = _httpClientFactory.CreateClient("MES_API");

            using var response = await client.PostAsJsonAsync("api/Product", product);

            // 如果新增成功，回傳 null
            if (response.IsSuccessStatusCode)
            {
                return null;
            }

            // 讀取 API 回傳的錯誤訊息
            var errorMessage = await response.Content.ReadAsStringAsync();

            return errorMessage;
        }


        // 修改產品
        public async Task<string?> UpdateProductAsync(string id, UpdateProductDto product)
        {
            var client = _httpClientFactory.CreateClient("MES_API");

            using var response = await client.PutAsJsonAsync(
                $"api/Product/{id}",
                product
            );

            // 修改成功
            if (response.IsSuccessStatusCode)
            {
                return null;
            }

            // 讀取 API 回傳的錯誤內容
            var errorContent = await response.Content.ReadAsStringAsync();

            try
            {
                using var document = System.Text.Json.JsonDocument.Parse(errorContent);

                if (document.RootElement.TryGetProperty("message", out var message))
                {
                    return message.GetString() ?? "修改產品失敗。";
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // API 回傳的內容不是有效 JSON
            }

            return $"修改產品失敗，HTTP 狀態碼：{(int)response.StatusCode}";
        }

        // 產品出庫
        public async Task<string?> IssueProductAsync(ProductIssueDto dto,string idempotencyKey)
        {
            var client = _httpClientFactory.CreateClient("MES_API");

            // 建立 HTTP POST 請求
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "api/Product/issue"
            );

            // 設定 Request Body
            request.Content = JsonContent.Create(dto);

            // 設定 Request Header
            request.Headers.Add("Idempotency-Key", idempotencyKey);

            // 發送請求
            using var response = await client.SendAsync(request);

            // 出庫成功
            if (response.IsSuccessStatusCode)
            {
                return null;
            }

            // 讀取 API 錯誤訊息
            var errorContent = await response.Content.ReadAsStringAsync();

            try
            {
                using var document =
                    System.Text.Json.JsonDocument.Parse(errorContent);

                if (document.RootElement.TryGetProperty("message", out var message))
                {
                    return message.GetString() ?? "產品出庫失敗。";
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // API 回傳內容不是有效 JSON
            }

            return $"產品出庫失敗，HTTP 狀態碼：{(int)response.StatusCode}";
        }

        // 刪除商品
        public async Task<bool> DeleteProductAsync(string id)
        {
            var client = _httpClientFactory.CreateClient("MES_API");

            using var response = await client.DeleteAsync(
                $"api/Product/{Uri.EscapeDataString(id)}"
            );

            return response.IsSuccessStatusCode;
        }

    }
}
