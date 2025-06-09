using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using StockExchange.Business.Domain;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Data.Repositories;
using System;


var builder = WebApplication.CreateBuilder(args);
builder.Logging.AddConsole();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<AlphaVantageClient>();
builder.Services.AddScoped<IAlphaVantageClient>(serviceProvider =>
{
    var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient();
    var config = serviceProvider.GetRequiredService<IConfiguration>();
    var apiKey = config.GetValue<string>("AlphaVantage:ApiKey");
    return new AlphaVantageClient(httpClient, apiKey);
});

builder.Services.AddScoped<IStockPriceService, StockPriceService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<StockService>();
builder.Services.AddScoped<PortfolioService>();
builder.Services.AddScoped<WatchlistService>();
builder.Services.AddScoped<IStockRepository>(sp => new StockRepository(connectionString));
builder.Services.AddScoped<IStockPriceRepository>(sp => new StockPriceRepository(connectionString));
builder.Services.AddScoped<IUserRepository>(sp => new UserRepository(connectionString));
builder.Services.AddScoped<IUser_StockRepository>(sp => new User_StockRepository(connectionString));
builder.Services.AddScoped<ITransactionRepository>(sp => new TransactionRepository(connectionString));

builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();