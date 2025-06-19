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

builder.Services.AddScoped<IUserRepository>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<UserRepository>>();
    return new UserRepository(connectionString, logger);
});
builder.Services.AddScoped<IStockRepository>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<StockRepository>>();
    return new StockRepository(connectionString, logger);
});
builder.Services.AddScoped<IStockPriceRepository>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<StockPriceRepository>>();
    return new StockPriceRepository(connectionString, logger);
});
builder.Services.AddScoped<IUser_StockRepository>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<User_StockRepository>>();
    return new User_StockRepository(connectionString, logger);
});
builder.Services.AddScoped<ITransactionRepository>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<TransactionRepository>>();
    return new TransactionRepository(connectionString, logger);
});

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