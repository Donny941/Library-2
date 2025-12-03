using Microsoft.AspNetCore.Mvc;

namespace Library_2.Controllers
{
    public class BackOfficeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View("Create");
        }
        public IActionResult Delete()
        {
            return View("Delete");
        }
    }
}
