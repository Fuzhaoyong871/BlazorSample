using Microsoft.AspNetCore.Mvc;
using System; // 新增：用于DateTime和控制台打印

// 命名空间要和项目一致（比如你的项目叫BlazorApp1，就写namespace BlazorApp1.Controllers）
namespace BlazorSample.Controllers
{
    // [ApiController]：标记这是API控制器，自动处理JSON、参数验证
    // [Route("api/[controller]")]：API路由，最终访问地址是 /api/LocalData
    [ApiController] 
    //特性
    [Route("api/[controller]")]
    public class LocalDataController : ControllerBase
    {
        // 1. GET接口：模拟“查询数据”（对应之前的CallGetApi）
        // 路由：GET /api/LocalData
        [HttpGet]
        public IActionResult GetLocalData()
        {
            // ===== 新增：实时感知调用（控制台打印，你能立刻看到）=====
            // 获取调用方IP
            var callerIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            // 打印调用信息到控制台
            Console.WriteLine($"【GET接口】{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - 调用方IP：{callerIp} 发起了查询请求");

            // 模拟返回本地数据（替代外部接口的JSON数据）
            var data = new
            {
                Id = 1,
                Title = "本地测试数据",
                Content = "这是本地API返回的GET数据",
                CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                CallerIp = callerIp // 新增：响应里携带调用方IP，方便核对
            };

            // ===== 实时返回成功响应（调用方立刻收到JSON）=====
            return Ok(new
            {
                Code = 200,       // 自定义状态码（成功）
                Success = true,   // 成功标识
                Message = "查询成功", // 提示信息
                Data = data       // 核心数据
            });
        }

        // 2. POST接口：模拟“提交数据并返回回执”（对应之前的CallPostApi）
        // 路由：POST /api/LocalData
        [HttpPost("post1")]
        public IActionResult PostLocalData([FromBody] OrderRequest request)
        {
            // ===== 新增：实时感知调用（控制台打印，你能立刻看到）=====
            var callerIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            Console.WriteLine($"【POST接口】{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - 调用方IP：{callerIp} 提交订单，参数：OrderNo={request?.OrderNo}, Goods={request?.Goods}, Quantity={request?.Quantity}");

            // ===== 新增：参数校验（返回失败响应）=====
            // 1. 校验请求参数是否为空
            if (request == null)
            {
                return BadRequest(new
                {
                    Code = 400,         // 自定义状态码（参数错误）
                    Success = false,    // 失败标识
                    Message = "提交失败：请求参数不能为空", // 失败原因
                    Data = (object?)null         // 无数据
                });
            }
            // 2. 校验订单号是否为空
            if (string.IsNullOrEmpty(request.OrderNo))
            {
                return BadRequest(new
                {
                    Code = 400,
                    Success = false,
                    Message = "提交失败：订单号不能为空",
                    Data = (object?)null
                });
            }
            // 3. 校验数量是否合法（大于0）
            if (request.Quantity <= 0)
            {
                return BadRequest(new
                {
                    Code = 400,
                    Success = false,
                    Message = "提交失败：商品数量必须大于0",
                    Data = (object?)null
                });
            }

            // 模拟处理提交的订单数据（参数合法时）
            var response = new
            {
                OrderNo = request.OrderNo,
                Goods = request.Goods,
                Quantity = request.Quantity,
                ResponseTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                CallerIp = callerIp
            };

            // ===== 实时返回成功响应（调用方立刻收到JSON）=====
            return Ok(new
            {
                Code = 200,
                Success = true,
                Message = "订单提交成功",
                Data = response
            });
        }

        // 定义POST请求的参数模型（接收Blazor页面传过来的订单数据）
        public class OrderRequest
        {
            public string? OrderNo { get; set; } // 订单号
            public string? Goods { get; set; }    // 商品名称
            public int? Quantity { get; set; }    // 数量
        }
    }
}