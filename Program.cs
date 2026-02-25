using BlazorSample.Components;
using BlazorSample.Services;

var builder = WebApplication.CreateBuilder(args);

// 注册Blazor组件（保留你的原有逻辑，适配.NET 8.0）
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 注册库存查询服务（保留）
builder.Services.AddScoped<InventoryService>();

// 核心：注册获取请求上下文的服务（必须，保留）
builder.Services.AddHttpContextAccessor();

// 注册HttpClient（纯相对地址，不配置任何绝对地址，保留）
builder.Services.AddHttpClient("LocalApi");

// 注册API控制器+中文显示配置（保留）
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();

// 环境配置（保留）
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// ======== 仅修改这部分：适配.NET 8.0的中间件顺序和静态文件配置 ========
// 1. .NET 8.0 标准中间件顺序（修正原有顺序，避免冲突）
app.UseHttpsRedirection();
app.UseStaticFiles(); // .NET 8.0 静态文件服务（替代9.0的MapStaticAssets）
app.UseRouting();     // 路由中间件放在静态文件之后（.NET 8.0 标准顺序）
app.UseAntiforgery();

// 映射端点（保留所有业务逻辑，仅确保无9.0特有API）
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers(); // API控制器端点（保留）

app.Run();