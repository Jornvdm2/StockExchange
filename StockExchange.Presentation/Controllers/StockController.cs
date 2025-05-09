using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Interfaces;
using StockExchange.Data.Entities;
using StockExchange.Data.Interfaces;
using System.Threading.Tasks;

namespace StockExchange.Presentation.Controllers
{
    public class StockController : Controller
    {
        private readonly IStockService _stockService;
        private readonly IStockRepository _stockRepository;

        public StockController(IStockService stockService, IStockRepository stockRepository)
        {
            _stockService = stockService;
            _stockRepository = stockRepository;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Initial load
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
            await _stockService.SaveStockDataAsync(symbol);

            var stock = await _stockRepository.GetStockByTickerAsync(symbol);
            return View(stock); // Pass the stock entity to the view
        }
    }
}

