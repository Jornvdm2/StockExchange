using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Interfaces;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using StockExchange.Presentation.Models;
using System.Diagnostics;
using System.Threading.Tasks;

namespace StockExchange.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStockService _stockService;
        private readonly IStockRepository _stockRepository;
        private readonly ILogger<StockController> _logger;

        public HomeController(IStockService stockService, IStockRepository stockRepository, ILogger<StockController> logger)
        {
            _stockService = stockService;
            _stockRepository = stockRepository;
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Loading home page.");
            return View();
        }

        public IActionResult Portfolio()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                ModelState.AddModelError("", "Stock symbol is required.");
                return View();
            }

            symbol = symbol.ToUpper();

            try
            {
                await _stockService.SaveStockDataAsync(symbol);

                var stock = await _stockRepository.GetStockByTickerAsync(symbol);
                return View(stock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching stock data.");
                ModelState.AddModelError("", "Error fetching stock data.");
                return View();
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
