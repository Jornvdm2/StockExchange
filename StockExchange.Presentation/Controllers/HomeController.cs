using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Domain;
using StockExchange.Business.Interfaces;
using StockExchange.Data.Interfaces;
using StockExchange.Presentation.Models;
using System.Diagnostics;
using System.Threading.Tasks;

namespace StockExchange.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStockService _stockService;

        public HomeController(IStockService stockService)
        {
            _stockService = stockService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Portfolio()
        {
            return View();
        }
        public async Task<IActionResult> Search(string query)
        {
            var results = string.IsNullOrWhiteSpace(query)
                ? new List<Stock>()
                : await _stockService.SearchStocksAsync(query);

            return View(results);
        }
    }
}

