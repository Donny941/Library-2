using Library_2.Models.Entity;
using Library_2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library_2.Controllers
{
    public class BackOfficeController : Controller
    {
        private readonly BookService _bookService;
        private readonly CategoryService _categoryService;
        private readonly UserService _userService;
        private readonly RentRecordService _rentService;

        public BackOfficeController(
            BookService bookService,
            CategoryService categoryService,
            UserService userService,
            RentRecordService rentService
            )
        {
            _bookService = bookService;
            _categoryService = categoryService;
            _userService = userService;
            _rentService = rentService;
        }


        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAll();
            return View(books);
        }

        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }


        [HttpPost]

        public async Task<IActionResult> Create(Book book)
        {

            book.Id = Guid.NewGuid();
            book.CreatedAt = DateTime.UtcNow;


            if (!ModelState.IsValid)
            {

                var categories = await _categoryService.GetAll();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", book.CategoryId);
                return View(book);
            }


            bool result = await _bookService.Create(book);

            if (result)
            {
                TempData["SuccessMessage"] = "Book created successfully!";
                return RedirectToAction("Index");
            }


            ModelState.AddModelError("", "Error creating book! Check database constraints or unique fields.");
            var categoriesReload = await _categoryService.GetAll();
            ViewBag.Categories = new SelectList(categoriesReload, "Id", "Name", book.CategoryId);
            return View(book);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var book = await _bookService.GetById(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "Book not found!";
                return RedirectToAction("Index");
            }

            var categories = await _categoryService.GetAll();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", book.CategoryId);

            return View("Create", book);
        }


        [HttpPost]

        public async Task<IActionResult> Edit(Guid id, Book book)
        {
            if (id != book.Id)
            {
                TempData["ErrorMessage"] = "Invalid book ID!";
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAll();
                ViewBag.Categories = new SelectList(categories, "Id", "Name", book.CategoryId);
                return View(book);
            }

            bool result = await _bookService.Update(book);

            if (result)
            {
                TempData["SuccessMessage"] = "Book updated successfully!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Error updating book!");

            var categoriesReload = await _categoryService.GetAll();
            ViewBag.Categories = new SelectList(categoriesReload, "Id", "Name", book.CategoryId);

            return View("Create", book);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _bookService.GetById(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "Book not found!";
                return RedirectToAction("Index");
            }

            return View(book);
        }


        [HttpPost, ActionName("Delete")]

        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            bool result = await _bookService.Delete(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Book deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot delete book! It may be currently rented or doesn't exist.";
            }

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Details(Guid id)
        {
            var book = await _bookService.GetById(id);

            if (book == null)
            {
                TempData["ErrorMessage"] = "Book not found!";
                return RedirectToAction("Index");
            }

            return View(book);
        }


        public async Task<IActionResult> ManageCategories()
        {
            var categories = await _categoryService.GetAll();
            return View(categories);
        }


        [HttpPost]

        public async Task<IActionResult> CreateCategory(string Name)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                TempData["ErrorMessage"] = "Category name is required!";
                return RedirectToAction("ManageCategories");
            }

            var category = new Category
            {
                Name = Name.Trim()
            };

            bool result = await _categoryService.Create(category);

            if (result)
            {
                TempData["SuccessMessage"] = "Category created successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Error creating category!";
            }

            return RedirectToAction("ManageCategories");
        }


        [HttpPost]

        public async Task<IActionResult> EditCategory(Guid Id, string Name)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                TempData["ErrorMessage"] = "Category name is required!";
                return RedirectToAction("ManageCategories");
            }

            var category = await _categoryService.GetById(Id);

            if (category == null)
            {
                TempData["ErrorMessage"] = "Category not found!";
                return RedirectToAction("ManageCategories");
            }

            category.Name = Name.Trim();
            bool result = await _categoryService.Update(category);

            if (result)
            {
                TempData["SuccessMessage"] = "Category updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Error updating category!";
            }

            return RedirectToAction("ManageCategories");
        }

        [HttpPost]

        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            bool result = await _categoryService.Delete(id);

            if (result)
            {
                TempData["SuccessMessage"] = "Category deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot delete category! It may have books associated or doesn't exist.";
            }

            return RedirectToAction("ManageCategories");
        }
    }
}