using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Business.Services;
using StockExchange.Presentation.Models;

namespace StockExchange.Presentation.Controllers
{
    public class StockController : Controller
    {
        private readonly StockService _stockService;
        private readonly PortfolioService _portfolioService;
        private readonly IStockPriceService _stockPriceService;
        private readonly ILogger<StockController> _logger;

        public StockController(
            StockService stockService,
            PortfolioService portfolioService,
            IStockPriceService stockPriceService,
            ILogger<StockController> logger)
        {
            _stockService = stockService;
            _portfolioService = portfolioService;
            _stockPriceService = stockPriceService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new StockDetailViewModel());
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
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating stock with symbol: {Symbol}", symbol);
                ModelState.AddModelError("", "An unexpected error occurred. Please try again later.");
            }

            return View(new StockDetailViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Stocks()
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving stocks list");
                ModelState.AddModelError("", "An unexpected error occurred while loading stocks.");
                return View(new List<StockDetailViewModel>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _stockService.DeleteStockAsync(id);
                return RedirectToAction("Stocks");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while deleting stock with ID: {Id}", id);
                ModelState.AddModelError("", "An unexpected error occurred while deleting the stock.");
                return await Stocks();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Buy(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Buy view for ticker: {Ticker}", ticker);
                ModelState.AddModelError("", "An error occurred while loading the Buy view.");
                return View(new StockDetailViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Sell(string ticker)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Sell view for ticker: {Ticker}", ticker);
                ModelState.AddModelError("", "An error occurred while loading the Sell view.");
                return View(new StockDetailViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string ticker)
        {
            try
            {
                int? userId = HttpContext.Session.GetInt32("UserId");
                var stock = await _portfolioService.GetStockWithOwnerAsync(userId, ticker);
                if (stock == null)
                {
                    return NotFound();
                }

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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stock detail for ticker: {Ticker}", ticker);
                ModelState.AddModelError("", "An error occurred while loading stock details.");
                return View(new StockDetailViewModel());
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetLatestPrice(int stockId)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching latest price for stock ID: {StockId}", stockId);
                return StatusCode(500, new { error = "An error occurred while retrieving the latest price." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHistoricalPrices(int stockId, string range)
        {
            try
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching historical prices for stock ID: {StockId}, Range: {Range}", stockId, range);
                return StatusCode(500, new { error = "An error occurred while retrieving historical prices." });
            }
        }
    }
}
