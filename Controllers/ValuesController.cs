using Microsoft.AspNetCore.Mvc;

// 命名空间要和项目一致（比如你的项目叫BlazorApp1，就写namespace BlazorApp1.Controllers）
namespace BlazorSample.Controllers
{
    // [ApiController]：标记这是API控制器，自动处理JSON、参数验证
    // [Route("api/[controller]")]：API路由，最终访问地址是 /api/LocalData
    [ApiController]
    [Route("api/[controller]")]
    public class LocalDataController : ControllerBase
    {
        // 1. GET接口：模拟“查询数据”（对应之前的CallGetApi）
        // 路由：GET /api/LocalData
        [HttpGet]
        public IActionResult GetLocalData()
        {
            // 模拟返回本地数据（替代外部接口的JSON数据）
            var data = new
            {
                Id = 1,
                Title = "本地测试数据",
                Content = "这是本地API返回的GET数据",
                CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            // 返回JSON格式数据
            return Ok(data);
        }

        // 2. POST接口：模拟“提交数据并返回回执”（对应之前的CallPostApi）
        // 路由：POST /api/LocalData
        [HttpPost]
        public IActionResult PostLocalData([FromBody] OrderRequest request)
        {
            // 模拟处理提交的订单数据
            var response = new
            {
                Success = true,
                Message = "订单提交成功",
                OrderNo = request.OrderNo,
                Goods = request.Goods,
                Quantity = request.Quantity,
                ResponseTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            // 返回处理后的回执数据
            return Ok(response);
        }

        // 定义POST请求的参数模型（接收Blazor页面传过来的订单数据）
        public class OrderRequest
        {
            public string OrderNo { get; set; } // 订单号
            public string Goods { get; set; }    // 商品名称
            public int Quantity { get; set; }    // 数量
        }
    }
}