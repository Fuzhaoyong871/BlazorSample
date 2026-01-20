using System.Net.Http.Json;
using BlazorSample.Models;

namespace BlazorSample.Services
{
    public class InventoryService
    {
        private readonly HttpClient _httpClient;

        // 构造函数注入HttpClient
        public InventoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // 库存查询核心方法
        public async Task<string> QueryInventory(InventoryRequest request)
        {
            try
            {
                // 接口地址
                var apiUrl = "http://192.168.118.49:18081/datahubjson/KYMYLCERP/?method=WMS_ERP13";
                // 发送POST请求，自动把C#对象转成JSON
                var response = await _httpClient.PostAsJsonAsync(apiUrl, request);
                // 确保请求成功（失败会抛异常）
                response.EnsureSuccessStatusCode();
                // 返回接口的JSON结果
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return $"接口调用失败：{ex.Message}";
            }
        }
    }
}