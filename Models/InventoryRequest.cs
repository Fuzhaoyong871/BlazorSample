// InventoryRequest.cs
namespace BlazorSample.Models;

public class InventoryRequest
{
    public Data? data { get; set; } = new Data(); // 初始化Data
}

public class Data
{
    public List<Header>? header { get; set; } = new List<Header> { new Header() }; // 初始化Header列表并添加一个默认对象
}

public class Header
{
    public string warehouseId { get; set; } = "WH01";
    public string customerId { get; set; } = "OWH1JHP0001";
    public string? sku { get; set; }
    public string? skuDescr { get; set; }
    public string? lotAtt09 { get; set; }
    public string? lotAtt02 { get; set; }
    public string? lotAtt03 { get; set; }
    public string? lotAtt04 { get; set; }
    public string? sku_group3 { get; set; }
    public string zoneGroup { get; set; } = "B303";
    public int pageSize { get; set; } = 1;
    public int pageNo { get; set; } = 10;
}