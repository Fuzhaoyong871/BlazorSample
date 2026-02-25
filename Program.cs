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

// .NET 8.0 标准中间件顺序
app.UseHttpsRedirection();
app.UseStaticFiles(); // 替代.NET 9.0的MapStaticAssets
app.UseRouting();
app.UseAntiforgery();

// 修复：如果App.razor在Components文件夹下，需要加上命名空间
// 如果App.razor在项目根目录，直接用App即可
app.MapRazorComponents<BlazorSample.Components.App>()
    .AddInteractiveServerRenderMode();
app.MapControllers();

app.Run();