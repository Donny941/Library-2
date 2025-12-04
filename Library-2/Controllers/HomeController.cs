using System.Diagnostics;
using Library_2.Models;
using Library_2.Models.Entity;
using Library_2.Services;
using Microsoft.AspNetCore.Http;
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

        public async Task<IActionResult> Index()
        {
            try
            {

                List<Book> books = await _bookService.GetAll();


                return View(books);
            }
            catch (Exception ex)
            {

                TempData["ErrorMessage"] = "Error loading books: " + ex.Message;
                return View(new List<Book>());
            }
        }
        public IActionResult Login()
        {
            return View("Login");
        }
        public IActionResult Register()
        {
            return View("Register");
        }
        public IActionResult MyAccount()
        {
            return View("MyAccount");
        }

        [HttpPost]
        public IActionResult SignUp(User user)
        {
            user.Id = Guid.NewGuid();
            if (!ModelState.IsValid)
            {
                return View("Register", user);
            }


            bool result = this._userService.CreateAccount(user);

            if (result)
            {
                TempData["SuccessMessage"] = "Registration Complete! Sign-Up.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Error durign Registration!");
            return View("Register", user);
        }

        public IActionResult SignIn(User user)
        {
            User loggedInUser = this._userService.Login(user);

            if (loggedInUser is not null)
            {
                HttpContext.Session.SetString("UserId", loggedInUser.Id.ToString());
                HttpContext.Session.SetString("IsLoggedIn", "true");
                HttpContext.Session.SetString("Nickname", loggedInUser.Nickname);
                HttpContext.Session.SetString("IsAdmin", loggedInUser.IsAdmin.ToString().ToLower());

                TempData["SuccessMessage"] = $"Login Success! Welcome {loggedInUser.Nickname}!";
            }

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {

            HttpContext.Session.Remove("IsLoggedIn");

            HttpContext.Session.Remove("Nickname");
            HttpContext.Session.Remove("IsAdmin");

            HttpContext.Session.Clear();


            return RedirectToAction("Index", "Home");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
