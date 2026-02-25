// 移除：using BlazorSample.Components; （你的App.razor在根目录，不在此命名空间）
using BlazorSample.Services;

var builder = WebApplication.CreateBuilder(args);

// 注册Blazor组件（保留原有逻辑）
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 注册库存查询服务（保留）
builder.Services.AddScoped<InventoryService>();

// 核心：注册获取请求上下文的服务（保留）
builder.Services.AddHttpContextAccessor();

// 注册HttpClient（保留）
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

// .NET 8.0 标准中间件顺序（仅此处适配版本，业务逻辑不变）
app.UseHttpsRedirection();
app.UseStaticFiles(); // 替代.NET 9.0的MapStaticAssets
app.UseRouting();
app.UseAntiforgery();

// 映射端点（保留，因移除了Components引用，直接识别根目录的App）
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers(); // API控制器端点（保留）

app.Run();