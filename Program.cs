using BlazorSample.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); 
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
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers();

app.Run();