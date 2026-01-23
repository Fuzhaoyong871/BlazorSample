// InventoryRequest.cs
using System.ComponentModel.DataAnnotations;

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
    // 加必填验证：仓库ID不能为空，EditForm Model="@_request" 验证它的，否则时效
    [Required(ErrorMessage = "仓库ID不能为空",AllowEmptyStrings = false))]
    public string warehouseId { get; set; } = string.Empty;
    public string customerId { get; set; } = "OWHJHP0001";
    public string? sku { get; set; }
    public string? lotatt01 { get; set; }
    public string? lotatt02 { get; set; }
    public string? lotAtt04 { get; set; }
    public string? lotAtt05 { get; set; }
    public string? lotAtt06 { get; set; }
    public string? lotAtt08 { get; set; }
    public string lotAtt09 { get; set; }  =string.Empty; 
    public string lotAtt15 { get; set; }  =string.Empty;
    public int pageNo { get; set; } = 10;
}