using Microsoft.AspNetCore.Mvc;
using Library_2.Services;
using Library_2.Models.Entity;

namespace Library_2.Controllers
{
    public class BookListController : Controller
    {
        private readonly BookService _bookService;
        private readonly RentRecordService _rentRecordService;
        private readonly CategoryService _categoryService;


        public BookListController(BookService bookService, RentRecordService rentRecordService, CategoryService categoryService)
        {
            _bookService = bookService;
            _rentRecordService = rentRecordService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string search, Guid? category, string availability)
        {

            var books = await _bookService.GetAll();


            if (!string.IsNullOrEmpty(search))
            {
                books = books.Where(b =>
                    b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (b.Author != null && b.Author.Contains(search, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            if (category.HasValue)
            {
                books = books.Where(b => b.CategoryId == category.Value).ToList();
            }

            if (!string.IsNullOrEmpty(availability))
            {
                books = books.Where(b =>
                {
                    var isAvailable = b.BookRecord == null || !b.BookRecord.Any(r => r.ReturnedAt == DateTime.MinValue);
                    return availability == "available" ? isAvailable : !isAvailable;
                }).ToList();
            }
            ViewBag.Categories = await _categoryService.GetAll();

            ViewData["CurrentFilter"] = search;
            ViewData["CurrentCategory"] = category;
            ViewData["CurrentAvailability"] = availability;


            return View(books);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var book = await _bookService.GetById(id);
            if (book == null)
            {
                return NotFound();
            }
            return View("Detail", book);
        }

        [HttpPost]
        public async Task<IActionResult> RentBook(Guid bookId)
        {

            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString))
            {
                TempData["ErrorMessage"] = "You must be logged in to rent a book.";
                return RedirectToAction("Details", "BookList", new { id = bookId });
            }

            if (!Guid.TryParse(userIdString, out Guid userId))
            {
                TempData["ErrorMessage"] = "Invalid user session.";
                return RedirectToAction("Details", "BookList", new { id = bookId });
            }


            try
            {
                await _rentRecordService.RentBook(bookId, userId);
                TempData["SuccessMessage"] = "Book rented successfully!";
            }
            catch (InvalidOperationException ex)
            {

                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while trying to rent the book.";
            }


            return RedirectToAction("Details", "BookList", new { id = bookId });
        }



        [HttpPost]
        public async Task<IActionResult> ReturnBook(Guid rentId, Guid bookId)
        {

            var userIdString = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                TempData["ErrorMessage"] = "Session error. Please log in again.";

                return RedirectToAction("Details", "BookList", new { id = bookId });
            }

            try
            {

                await _rentRecordService.ReturnBook(rentId, userId);

                TempData["SuccessMessage"] = "Book returned successfully!";
            }
            catch (InvalidOperationException ex)
            {

                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "An error occurred while processing the return.";
            }


            return RedirectToAction("Index");
        }
    }
}