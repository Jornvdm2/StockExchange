using Microsoft.AspNetCore.Mvc;

namespace StockExchange.Presentation.Controllers
{
    public class StockController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
