using System.Diagnostics;
using Library_2.Models;
using Library_2.Models.Entity;
using Library_2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly BookService _bookService;
        private readonly CategoryService _categoryService;
        private readonly UserService _userService;
        private readonly RentRecordService _rentService;

        public HomeController(
            ILogger<HomeController> logger,
            BookService bookService,
            CategoryService categoryService,
            UserService userService,
            RentRecordService rentService
            )
        {
            _logger = logger;
            _bookService = bookService;
            _categoryService = categoryService;
            _userService = userService;
            _rentService = rentService;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View("Login");
        }
        public IActionResult Register()
        {
            return View("Register");
        }

        public IActionResult SignUp(User user)
        {

            bool result = this._userService.CreateAccount(user);


            return View("Login");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
