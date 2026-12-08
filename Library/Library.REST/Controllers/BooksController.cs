using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Library.Common.Services;
using Library.Infrastructure.Models;
using Library.REST.Models;

namespace Library.REST.Controllers
{
    // Контролер для операцій над книгами (Book) за принципами REST API
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class BooksController : ControllerBase
    {
        private readonly ICrudServiceAsync<BookModel> _bookService;
        private readonly UserManager<LibraryUser> _userManager;

        public BooksController(ICrudServiceAsync<BookModel> bookService, UserManager<LibraryUser> userManager)
        {
            _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        // GET /api/books?page=1&amount=10
        // Отримання списку книг з підтримкою пагінації — відкритий для всіх (без авторизації)
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<BookDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int amount = 10)
        {
            var books = await _bookService.ReadAllAsync(page, amount);
            var dtos = books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                PublicationYear = b.PublicationYear,
                PageCount = b.PageCount,
                IsAvailable = b.IsAvailable
            });

            return Ok(dtos);
        }

        // GET /api/books/{id}
        // Отримання книги за унікальним ідентифікатором — відкритий для всіх (без авторизації)
        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Книгу з ідентифікатором '{id}' не знайдено." });
            }

            var dto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                PageCount = book.PageCount,
                IsAvailable = book.IsAvailable
            };

            return Ok(dto);
        }

        // POST /api/books/{id}/borrow
        // Бронювання / оренда книги — потребує авторизації (доступно User, Librarian, Admin)
        [HttpPost("{id:guid}/borrow")]
        [Authorize(Roles = "User,Librarian,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Borrow([FromRoute] Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Книгу з ідентифікатором '{id}' не знайдено." });
            }

            if (!book.IsAvailable)
            {
                return BadRequest(new { message = $"Книга '{book.Title}' вже заброньована." });
            }

            book.IsAvailable = false;
            await _bookService.UpdateAsync(book);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    user.BorrowedBookIds.Add(book.Id);
                    user.BorrowHistory.Add(book.Id);
                    await _userManager.UpdateAsync(user);
                }
            }

            return Ok(new
            {
                message = $"Книгу '{book.Title}' успішно заброньовано.",
                bookId = book.Id,
                borrowedBy = User.Identity?.Name
            });
        }

        // POST /api/books
        // Створення нової книги — доступно лише Librarian або Admin
        [HttpPost]
        [Authorize(Roles = "Librarian,Admin")]
        [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var book = new BookModel
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                PublicationYear = dto.PublicationYear,
                PageCount = dto.PageCount,
                IsAvailable = true
            };

            var success = await _bookService.CreateAsync(book);
            if (!success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не вдалося зберегти книгу в базі даних." });
            }

            var resultDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                PageCount = book.PageCount,
                IsAvailable = book.IsAvailable
            };

            return CreatedAtAction(nameof(GetById), new { id = book.Id }, resultDto);
        }

        // PUT /api/books/{id}
        // Оновлення існуючої книги — доступно лише Librarian або Admin
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Librarian,Admin")]
        [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateBookDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Книгу з ідентифікатором '{id}' не знайдено для оновлення." });
            }

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.ISBN = dto.ISBN;
            book.PublicationYear = dto.PublicationYear;
            book.PageCount = dto.PageCount;
            book.IsAvailable = dto.IsAvailable;

            var success = await _bookService.UpdateAsync(book);
            if (!success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не вдалося оновити книгу в базі даних." });
            }

            var resultDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                PageCount = book.PageCount,
                IsAvailable = book.IsAvailable
            };

            return Ok(resultDto);
        }

        // DELETE /api/books/{id}
        // Видалення книги — доступно лише Admin
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var book = await _bookService.ReadAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Книгу з ідентифікатором '{id}' не знайдено для видалення." });
            }

            var success = await _bookService.RemoveAsync(book);
            if (!success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не вдалося видалити книгу з бази даних." });
            }

            return NoContent();
        }
    }
}
