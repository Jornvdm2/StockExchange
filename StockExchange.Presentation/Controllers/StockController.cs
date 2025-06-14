using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Data.Repositories;
using StockExchange.Presentation.Models;
using System.Diagnostics;
using System.Threading.Tasks;
using StockExchange.Presentation.Models;
using Microsoft.AspNetCore.Authorization;

namespace StockExchange.Presentation.Controllers
{
    public class StockController : Controller
    {
        private readonly IStockPriceService _stockPriceService;
        private readonly PortfolioService _portfolioService;
        private readonly StockService _stockService;
        public StockController(StockService stockService, PortfolioService portfolioService, IStockPriceService stockPriceService)
        {
            _stockService = stockService;
            _portfolioService = portfolioService;
            _stockPriceService = stockPriceService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new StockDetailViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Stocks()
        {
            var stocks = await _stockService.GetAllStocksAsync();
            var viewModel = stocks.Select(s => new StockDetailViewModel
            {
                StockId = s.Id,
                Ticker = s.Ticker,
                Name = s.Name
            }).ToList();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                ModelState.AddModelError("", "Stock symbol is required.");
                return View(new StockDetailViewModel());
            }

            symbol = symbol.ToUpper();

            try
            {
                await _stockService.SaveStockDataAsync(symbol);
                ViewBag.SuccessMessage = $"Stock '{symbol}' has been added successfully!";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while adding the stock.");
            }

            return View(new StockDetailViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Buy(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "User");
            }

            var stock = await _stockService.GetStockByTickerAsync(ticker);
            if (stock == null)
            {
                return NotFound();
            }

            var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
            var holding = portfolio.Holdings.FirstOrDefault(h => h.Ticker == ticker);

            var model = new StockDetailViewModel
            {
                Ticker = stock.Ticker,
                Name = stock.Name,
                QuantityOwned = holding?.Quantity ?? 0
            };

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Sell(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "User");
            }

            var stock = await _stockService.GetStockByTickerAsync(ticker);
            if (stock == null)
            {
                return NotFound();
            }

            var portfolio = await _portfolioService.GetPortfolioAsync(userId.Value);
            var holding = portfolio.Holdings.FirstOrDefault(h => h.Ticker == ticker);

            var model = new StockDetailViewModel
            {
                Ticker = stock.Ticker,
                Name = stock.Name,
                QuantityOwned = holding?.Quantity ?? 0
            };

            return View(model);
        }

        public async Task<IActionResult> Detail(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            var stock = await _portfolioService.GetStockWithOwnerAsync(userId, ticker);
            var latestPrice = await _stockPriceService.GetLatestPriceAsync(stock.Id);

            var viewModel = new StockDetailViewModel
            {
                StockId = stock.Id,
                Ticker = stock.Ticker,
                Name = stock.Name,
                QuantityOwned = stock.QuantityOwned,
                CurrentPrice = latestPrice?.Close ?? 0,
                Timestamp = latestPrice?.Timestamp ?? DateTime.MinValue

            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetLatestPrice(int stockId)
        {
            var price = await _stockPriceService.GetLatestPriceAsync(stockId);
            if (price == null)
            {
                return NotFound();
            }

            return Json(new
            {
                currentPrice = price.Close,
                timestamp = price.Timestamp.ToLocalTime().ToString("o") 
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetHistoricalPrices(int stockId, string range)
        {
            var prices = await _stockPriceService.GetHistoricalPricesAsync(stockId, range);
            if (prices == null || prices.Count == 0)
            {
                return NotFound();
            }

            var chartData = prices.Select(p => new
            {
                time = p.Timestamp.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                close = p.Close
            });

            return Json(chartData);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _stockService.DeleteStockAsync(id);
                TempData["SuccessMessage"] = "Stock and all associated prices deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting stock: {ex.Message}";
            }

            return RedirectToAction("Stocks");
        }
    }
}
