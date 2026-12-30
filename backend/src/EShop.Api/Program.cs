using EShop.Api.Extensions;
using EShop.Application;
using EShop.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddShopWebHostHardening();
builder.Services.AddControllers();
builder.Services.AddShopApiBehavior();
builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddShopResponseCompression();
builder.Services.AddShopOutputCache();
builder.Services.AddShopRateLimiting();
builder.Services.AddShopAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddShopCors(builder.Configuration);

WebApplication app = builder.Build();

await app.InitializeShopDatabaseAsync();
app.UseShopPipeline();

app.Run();

public partial class Program;
