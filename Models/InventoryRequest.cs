// InventoryRequest.cs
namespace BlazorSample.Models;

public class InventoryRequest
{
    public Data data { get; set; } = new Data();
}

public class Data
{
    public List<Header> header { get; set; } = new List<Header> { new Header() };
}

public class Header
{
    public string warehouseId { get; set; } = "WH01";
    public string customerId { get; set; } = "OWHJHP0001";
    public string? sku { get; set; } = "LC000066-2";
    public string? lotatt01 { get; set; }
    public string? lotatt02 { get; set; }
    public string? lotAtt04 { get; set; }
    public string? lotAtt05 { get; set; }
    public string? lotAtt06 { get; set; }
    public string? lotAtt08 { get; set; }
    public string lotAtt09 { get; set; } = string.Empty;
    public int lotAtt15 { get; set; } = 0;
    public int pageNo { get; set; } = 10; 
}