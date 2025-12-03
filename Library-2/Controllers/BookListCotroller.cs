using Microsoft.AspNetCore.Mvc;

namespace Library_2.Controllers
{
    public class BookListCotroller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail()
        {
            return View("Detail");
        }
    }
}
