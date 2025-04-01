using Microsoft.AspNetCore.Mvc;

namespace StockExchange.Presentation.Controllers
{
    public class WatchlistController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
