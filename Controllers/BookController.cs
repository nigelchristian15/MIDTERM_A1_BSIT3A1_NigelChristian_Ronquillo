
using LibraryManagementSystem.Services;
using LibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _service;
        public BookController(IBookService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var books = await _service.GetAllAsync();
            return View(books);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View(new AddBookViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(AddBookViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var book = await _service.CreateBookAsync(vm);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _service.GetByIdAsync(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteBookAsync(id);
            if (!ok) return NotFound();
            return Ok(new { deleted = true });
        }

        // ----- Book Copies (Modal Form) -----
        [HttpGet]
        public IActionResult AddCopyModal(int bookId)
        {
            var vm = new AddBookCopyViewModel { BookId = bookId };
            return PartialView("_AddCopyModal", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCopy(AddBookCopyViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                // Return partial with validation messages to re-render modal
                return PartialView("_AddCopyModal", vm);
            }
            await _service.AddCopyAsync(vm);
            // Return a small success JSON used by JS to refresh copies list
            return Json(new { ok = true });
        }

        [HttpGet]
        public async Task<IActionResult> CopiesList(int bookId)
        {
            var book = await _service.GetByIdAsync(bookId);
            if (book == null) return NotFound();
            return PartialView("_CopiesList", book.Copies.OrderByDescending(c => c.Id).ToList());
        }
    }
}
