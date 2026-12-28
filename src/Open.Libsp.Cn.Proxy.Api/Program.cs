using Open.Libsp.Cn.Proxy.Api;
using Open.Libsp.Cn.Proxy.Api.Middleware;
using Open.Libsp.Cn.Proxy.Application;
using Open.Libsp.Cn.Proxy.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddApiErrorHandling();

// Layer composition.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// OpenAPI document + Scalar UI (/scalar/v1).
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthorization();

app.MapGet("/", () =>
    Results.Text(DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"), "text/plain; charset=utf-8"));

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapControllers();

app.Run();
