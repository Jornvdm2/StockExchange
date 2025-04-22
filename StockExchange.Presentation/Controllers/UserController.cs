using Microsoft.AspNetCore.Mvc;

namespace StockExchange.Presentation.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using StockExchange.Business.Interfaces;
    using StockExchange.Presentation.Models;
    using System.Threading.Tasks;

    public class UserController : Controller
    {
        private readonly IUserService _userService;

        // Inject IUserService in the controller constructor
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // Display the registration form (GET)
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Handle the form submission (POST)
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Password != model.ConfirmPassword)
                {
                    ModelState.AddModelError("", "Passwords do not match.");
                    return View(model);
                }

                var result = await _userService.RegisterUserAsync(model.Username, model.Email, model.Password);

                if (result)
                {
                    return RedirectToAction("Login");
                }
                else
                {
                    ModelState.AddModelError("", "Username is already taken.");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _userService.LoginAsync(model.Username, model.Password);

                if (result)
                {
                    HttpContext.Session.SetString("Username", model.Username);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Invalid login credentials.");
                }
            }

            return View(model);
        }
    }

}
