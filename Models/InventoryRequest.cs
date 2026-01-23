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
    // 修复1：加[Required] + 默认值string.Empty（解决初始化+验证触发）
    [Required(ErrorMessage = "仓库ID不能为空")]
    public string warehouseId { get; set; } = string.Empty;

    // 修复2：加[Required]（如果需要校验） + 改默认值为string.Empty
    [Required(ErrorMessage = "客户ID不能为空")]
    public string customerId { get; set; } = string.Empty;

    // 以下字段保持你的逻辑，无问题
    public string? sku { get; set; }
    public string? lotatt01 { get; set; }
    public string? lotatt02 { get; set; }
    public string? lotAtt04 { get; set; }
    public string? lotAtt05 { get; set; }
    public string? lotAtt06 { get; set; }
    public string? lotAtt08 { get; set; }

    // 修复3：给non-nullable字段设默认值（解决编译错误）
    public string lotAtt09 { get; set; } = string.Empty;
    public string lotAtt15 { get; set; } = string.Empty;

    public int pageNo { get; set; } = 10;
}