using Microsoft.AspNetCore.Mvc;

namespace StockExchange.Presentation.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
