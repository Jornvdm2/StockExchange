using Microsoft.AspNetCore.Mvc;

namespace StockExchange.Presentation.Controllers
{
    public class StockPriceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
