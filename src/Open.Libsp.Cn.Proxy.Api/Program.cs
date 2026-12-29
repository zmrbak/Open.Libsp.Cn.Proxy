using Open.Libsp.Cn.Proxy.Api;
using Open.Libsp.Cn.Proxy.Api.Middleware;
using Open.Libsp.Cn.Proxy.Application;
using Open.Libsp.Cn.Proxy.Infrastructure;
using Scalar.AspNetCore;

// ============================================================================
// WebApi 启动入口（组合根）
// 负责注册各层依赖、配置中间件管道、映射端点。
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// --- 基础 WebApi 服务 ---
builder.Services.AddControllers();
// OpenAPI 文档与 Scalar 交互界面。
builder.Services.AddOpenApi();
// 注册异常处理器责任链（Validation/Domain/LibspApiException -> 对应 Handler）。
builder.Services.AddApiErrorHandling();

// --- 按 DDD 分层组合依赖 ---
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// 仅在开发环境暴露 OpenAPI 文档（/openapi/v1.json）与 Scalar UI（/scalar/v1）。
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// --- 请求管道 ---
// 异常处理中间件放在最前面，确保后续任意环节抛出的已注册异常都能转为统一 JSON。
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthorization();

// 根路径返回服务器当前时间，便于快速确认服务是否存活。
app.MapGet("/", () =>
    Results.Text(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"), "text/plain; charset=utf-8"));

// 健康检查端点。
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapControllers();

app.Run();
