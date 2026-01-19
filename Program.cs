using BlazorSample.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ========== 新增1：注册HttpContextAccessor（核心，获取当前IIS请求上下文） ==========
builder.Services.AddHttpContextAccessor();
// 2. 【关键新增】注册带BaseAddress的命名HttpClient（LocalApi）
// ========== 修改2：简化HttpClient配置（适配本地+IIS） ==========
builder.Services.AddHttpClient("LocalApi", client =>
{
    // 仅开发环境配置本地端口，生产环境（IIS）不设置BaseAddress（自动适配）
    if (builder.Environment.IsDevelopment())
    {
        client.BaseAddress = new Uri("https://localhost:7251/");
    }
    // 生产环境：不手动设置BaseAddress，让HttpClient自动拼接当前站点地址
});
// 注册API控制器+JSON配置（保留你的中文显示逻辑）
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

app.UseHttpsRedirection();

// ========== 修改3：添加UseRouting（必须在UseAntiforgery之前） ==========
app.UseRouting();

// ========== 修改4：调整UseAntiforgery顺序（必须在UseRouting之后） ==========
app.UseAntiforgery();

app.MapStaticAssets();

// 映射Blazor组件端点
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// 启用API控制器路由（核心，不能删）
app.MapControllers();

app.Run();