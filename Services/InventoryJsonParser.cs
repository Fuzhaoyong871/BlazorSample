// 路径：BlazorSample/Services/InventoryJsonParser.cs
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlazorSample.Services
{
    // 专门负责解析库存JSON的工具类
    public static class InventoryJsonParser
    {
        // 核心方法：输入JSON字符串，输出解析后的库存数据
        public static InventoryResponseData? ParseInventoryJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // 解析外层JSON
                var fullResponse = JsonSerializer.Deserialize<JsonElement>(json, options);
                // 提取data字段
                if (fullResponse.TryGetProperty("data", out var dataElement))
                {
                    return JsonSerializer.Deserialize<InventoryResponseData>(dataElement.ToString(), options);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"解析库存JSON失败：{ex.Message}");
                return null;
            }
        }

        // 和方式1里一样的模型类（抽离到这里）
        public class InventoryResponseData
        {
            public List<InventoryDetail> details { get; set; } = new List<InventoryDetail>();
            public List<object> header { get; set; } = new List<object>();
        }

        public class InventoryDetail
        {
            public string warehouseId { get; set; } = string.Empty;
            public string customerId { get; set; } = string.Empty;
            public string sku { get; set; } = string.Empty;
            public int stockQty { get; set; }
            public int availableQty { get; set; }
            public int lockedQty { get; set; }
            public string updateTime { get; set; } = string.Empty;
        }
    }
}