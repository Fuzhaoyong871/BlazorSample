using BlazorSample.Components;

var builder = WebApplication.CreateBuilder(args);

// 1. 注册Blazor组件
builder.Services.AddRazorComponents()
    .AddInteractiveServerRenderMode();

// 2. 读取配置文件里的API基础地址
var apiBaseUrl = builder.Configuration["ApiConfig:LocalApiBaseUrl"];

// 3. 注册HttpClient，用配置的基础地址（不用硬编码）
builder.Services.AddHttpClient("LocalApi", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

// 4. 注册API控制器+中文配置（保留）
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.JsonSerializerOptions.WriteIndented = true;
    });

var app = builder.Build();

// 环境配置+中间件（保留）
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapControllers();

app.Run();