using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Library.Common.Services;
using Library.Infrastructure.Models;

namespace Library.MVC.Controllers
{
    // MVC контролер для веб-інтерфейсу керування книгами (Додаткове завдання на +2 бали)
    public class BooksController : Controller
    {
        private readonly ICrudServiceAsync<BookModel> _bookService;

        public BooksController(ICrudServiceAsync<BookModel> bookService)
        {
            _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
        }

        // GET: /Books
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.ReadAllAsync();
            return View(books);
        }

        // GET: /Books/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // GET: /Books/Create
        public IActionResult Create()
        {
            return View(new BookModel
            {
                PublicationYear = DateTime.Now.Year,
                PageCount = 100,
                IsAvailable = true
            });
        }

        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookModel book)
        {
            if (ModelState.IsValid)
            {
                book.Id = Guid.NewGuid();
                book.IsAvailable = true;
                await _bookService.CreateAsync(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: /Books/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: /Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, BookModel book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                await _bookService.UpdateAsync(book);
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: /Books/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        // POST: /Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book != null)
            {
                await _bookService.RemoveAsync(book);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
