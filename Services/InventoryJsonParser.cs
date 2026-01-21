// 路径：BlazorSample/Services/InventoryJsonParser.cs
using System.Text.Json;

namespace BlazorSample.Services
{
    // 专门负责解析库存JSON的工具类（适配你的真实JSON结构）
    public static class InventoryJsonParser
    {
        // 核心方法：输入JSON字符串，输出解析后的库存数据列表
        public static List<InventoryItem>? ParseInventoryJson(string json)
        {
            // 空值校验
            if (string.IsNullOrEmpty(json))
                return new List<InventoryItem>();

            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true // 只保留必要的配置，忽略大小写
                };

                // 第一步：解析根节点为 RootResponse（匹配你的JSON结构）
                var rootResponse = JsonSerializer.Deserialize<RootResponse>(json, options);

                // 第二步：层层提取真实数据（Response → items → item数组）
                if (rootResponse?.Response?.items?.item != null)
                {
                    return rootResponse.Response.items.item;
                }
                else
                {
                    Console.WriteLine("JSON解析失败：未找到有效数据节点（Response.items.item）");
                    return new List<InventoryItem>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"解析库存JSON失败：{ex.Message}");
                return new List<InventoryItem>();
            }
        }

        // ========== 以下是匹配你真实JSON结构的模型类 ==========
        // 根节点模型（对应你的JSON最外层）
        public class RootResponse
        {
            public Response Response { get; set; } = new Response();
        }

        // Response节点模型
        public class Response
        {
            public ReturnInfo @return { get; set; } = new ReturnInfo();
            public Items items { get; set; } = new Items();
        }

        // return节点模型（返回状态）
        public class ReturnInfo
        {
            public string returnCode { get; set; } = string.Empty;
            public string returnDesc { get; set; } = string.Empty;
            public string returnFlag { get; set; } = string.Empty;
        }

        // items节点模型（包含数据列表）
        public class Items
        {
            public List<InventoryItem> item { get; set; } = new List<InventoryItem>();
        }

        // 核心数据模型（库存明细，匹配item数组里的字段）
        public class InventoryItem
        {
            public string warehouseId { get; set; } = string.Empty;
            public string customerId { get; set; } = string.Empty;
            public string sku { get; set; } = string.Empty;
            public string skuDescr1 { get; set; } = string.Empty;
            // 如需添加其他字段，直接在这里加（比如 alternate、batch 等）
            public string lotAtt04 { get; set; } = string.Empty;
            public string lotAtt05 { get; set; } = string.Empty;
            public string lotAtt15 { get; set; } = string.Empty;
        }
    }
}