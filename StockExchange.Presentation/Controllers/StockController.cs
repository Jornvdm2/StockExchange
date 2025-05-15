using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Interfaces;
using StockExchange.Data.Interfaces;
using StockExchange.Presentation.Models;
using System.Diagnostics;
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
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                ModelState.AddModelError("", "Stock symbol is required.");
                return View();
            }

            symbol = symbol.ToUpper();


            await _stockService.SaveStockDataAsync(symbol);

            var stock = await _stockRepository.GetStockByTickerAsync(symbol);
            return View(stock);
        }
    }
}
