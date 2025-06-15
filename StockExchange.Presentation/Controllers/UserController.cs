using Microsoft.AspNetCore.Mvc;
using StockExchange.Business.Services;
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Logging;

namespace StockExchange.Presentation.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using StockExchange.Business.Interfaces;
    using StockExchange.Presentation.Models;
    using System.Threading.Tasks;

    public class UserController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(UserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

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

                try
                {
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
               
                catch (InvalidOperationException ex) 
                {
                    ModelState.AddModelError("", "We're experiencing technical issues. Please try again later."); 
                    return View(model);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during user registration for username: {Username}", model.Username);
                    ModelState.AddModelError("", "An unexpected error occurred during registration. Please try again later.");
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
                try
                {
                    var user = await _userService.LoginAsync(model.Username, model.Password);
                    if (user != null)
                    {
                        model.UserId = user.Id;
                        HttpContext.Session.SetInt32("UserId", model.UserId);
                        HttpContext.Session.SetString("Username", user.Username);
                        HttpContext.Session.SetString("Role", user.Role);
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Invalid username or password.");
                    }
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", "We're experiencing technical issues. Please try again later.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error during login for username: {Username}", model.Username);
                    ModelState.AddModelError("", "An unexpected error occurred during login. Please try again later.");
                }
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "User");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logout");
                return RedirectToAction("Login", "User");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Users()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                var viewModel = users.Select(u => new UserViewModel
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email
                }).ToList();
                return View(viewModel);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", "We're experiencing technical issues. Please try again later.");
                return View(new List<UserViewModel>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while retrieving users list");
                ViewBag.ErrorMessage = "An unexpected error occurred while loading users.";
                return View(new List<UserViewModel>());
            }
        }
    }
}