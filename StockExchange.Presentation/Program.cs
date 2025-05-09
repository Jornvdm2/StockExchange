using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StockExchange.Business.ExternalApi;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Data.Interfaces;
using StockExchange.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.AddConsole();

// Get connection string from config
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Register HttpClient and AlphaVantageClient
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<AlphaVantageClient>();

// Register Business Services
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<IUserService, UserService>();

// Register Repositories with connection string injection
builder.Services.AddScoped<IStockRepository>(sp => new StockRepository(connectionString));
builder.Services.AddScoped<IStockPriceRepository>(sp => new StockPriceRepository(connectionString));
builder.Services.AddScoped<IUserRepository>(sp => new UserRepository(connectionString)); // Only if UserRepository exists

// MVC & Session
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Build the app
var app = builder.Build();

// Middleware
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

// Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

