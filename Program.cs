using Microsoft.EntityFrameworkCore;
using MicrosoftCrop_MSFT_.ServiceContract;
using MicrosoftCrop_MSFT_.Services;
using StockAppwithxUnit.Data;
using StockAppwithxUnit.ServiceContract;
using StockAppwithxUnit.Services;
using StocksApp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IFinnhubService, FinnhubService>();
builder.Services.AddScoped<IStocksService, StocksService>();
builder.Services.Configure<TradingOptions>(builder.Configuration.GetSection("TradingOptions"));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TestDb"));
var app = builder.Build();


app.UseStaticFiles();
app.UseRouting();
app.MapControllers();


app.Run();
