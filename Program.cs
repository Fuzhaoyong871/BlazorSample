using BlazorSample.Components;
using BlazorSample.Services;

var builder = WebApplication.CreateBuilder(args);

// 注册Blazor组件
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
// 注册库存查询服务
builder.Services.AddScoped<InventoryService>();

// 核心：注册获取请求上下文的服务（必须）
builder.Services.AddHttpContextAccessor();

// 注册HttpClient（纯相对地址，不配置任何绝对地址）
builder.Services.AddHttpClient("LocalApi");

// 注册API控制器+中文显示配置
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();

// 环境配置
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// 中间件顺序（固定写法，不用改）
app.UseHttpsRedirection();
app.UseRouting();
app.UseAntiforgery();

// 映射端点
//app.MapStaticAssets();
app.UseStaticFiles(); // 这是 .NET 8.0 中提供静态文件的标准方法
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();阿飞
app.MapControllers();

app.Run();