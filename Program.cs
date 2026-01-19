using BlazorSample.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ========== 新增1：注册HttpContextAccessor（核心，获取当前IIS请求上下文） ==========
builder.Services.AddHttpContextAccessor();

// ========== 修改：调整HttpClient注册方式，关联当前请求的BaseAddress ==========
builder.Services.AddHttpClient("LocalApi", (serviceProvider, client) =>
{
    if (builder.Environment.IsDevelopment())
    {
        // 开发环境用固定本地端口
        client.BaseAddress = new Uri("https://localhost:7251/");
    }
    else
    {
        // 生产环境（IIS）：从当前请求上下文获取站点BaseAddress
        var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            var request = httpContext.Request;
            // 自动拼接当前IIS站点的绝对地址（如http://你的IP/BlazorDemoTest/）
            client.BaseAddress = new Uri($"{request.Scheme}://{request.Host}{request.PathBase}/");
        }
    }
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
app.UseRouting(); // 必须在UseAntiforgery之前
app.UseAntiforgery(); // 必须在UseRouting之后

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers(); // API路由核心（不能删）

app.Run();