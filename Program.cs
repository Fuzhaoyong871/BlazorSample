using BlazorSample.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient(); // 新增：注册HttpClient服务
// 2. 【关键新增】注册带BaseAddress的命名HttpClient（LocalApi）
// 解决“无法解析相对URI”的核心配置

builder.Services.AddHttpClient("LocalApi", client =>
{
    // 自动读取VS运行的端口，不写死（优先取HTTPS地址）
    var appUrls = builder.Configuration["ASPNETCORE_URLS"];
    // 兜底值：如果读取不到，用VS常见的测试端口
    string baseUrl = "https://localhost:7251";

    if (!string.IsNullOrEmpty(appUrls))
    {
        // 从VS的运行地址中提取第一个HTTPS地址（比如https://localhost:7251）
        var httpsUrl = appUrls.Split(';').FirstOrDefault(u => u.StartsWith("https"));
        if (!string.IsNullOrEmpty(httpsUrl))
        {
            baseUrl = httpsUrl;
        }
    }

    // 关键：确保BaseAddress以/结尾，避免拼接路径出错
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
});

// ========== 【修改点1：合并AddControllers()，只保留1次，挂JSON配置】 ==========
// 删掉原来分开的2行AddControllers()，合并成这1行
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 关闭Unicode转义，显示中文
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        // 可选：加个缩进，返回的JSON更易读
        options.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
// 3. 启用控制器路由（必须有这行，API才能被访问）
app.MapControllers();

app.Run();