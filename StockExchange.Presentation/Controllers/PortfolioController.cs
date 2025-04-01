using Microsoft.AspNetCore.Mvc;

namespace StockExchange.Presentation.Controllers
{
    public class PortfolioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
