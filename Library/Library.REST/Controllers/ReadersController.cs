using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Library.Common.Services;
using Library.Infrastructure.Models;
using Library.REST.Models;

namespace Library.REST.Controllers
{
    // Контролер для операцій над читачами (Reader) за принципами REST API
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ReadersController : ControllerBase
    {
        private readonly ICrudServiceAsync<ReaderModel> _readerService;

        public ReadersController(ICrudServiceAsync<ReaderModel> readerService)
        {
            _readerService = readerService ?? throw new ArgumentNullException(nameof(readerService));
        }

        // GET /api/readers?page=1&amount=10
        // Отримання списку читачів — доступно лише Librarian або Admin
        [HttpGet]
        [Authorize(Roles = "Librarian,Admin")]
        [ProducesResponseType(typeof(IEnumerable<ReaderDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int amount = 10)
        {
            var readers = await _readerService.ReadAllAsync(page, amount);
            var dtos = readers.Select(r => new ReaderDto
            {
                Id = r.Id,
                FullName = r.FullName,
                Email = r.Email
            });

            return Ok(dtos);
        }

        // GET /api/readers/{id}
        // Отримання читача за ID — доступно лише Librarian або Admin
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Librarian,Admin")]
        [ProducesResponseType(typeof(ReaderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var reader = await _readerService.ReadAsync(id);
            if (reader == null)
            {
                return NotFound(new { message = $"Читача з ідентифікатором '{id}' не знайдено." });
            }

            var dto = new ReaderDto
            {
                Id = reader.Id,
                FullName = reader.FullName,
                Email = reader.Email
            };

            return Ok(dto);
        }

        // POST /api/readers
        // Створення нового читача — доступно лише Librarian або Admin
        [HttpPost]
        [Authorize(Roles = "Librarian,Admin")]
        [ProducesResponseType(typeof(ReaderDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateReaderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reader = new ReaderModel
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email
            };

            var success = await _readerService.CreateAsync(reader);
            if (!success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не вдалося зберегти читача в базі даних." });
            }

            var resultDto = new ReaderDto
            {
                Id = reader.Id,
                FullName = reader.FullName,
                Email = reader.Email
            };

            return CreatedAtAction(nameof(GetById), new { id = reader.Id }, resultDto);
        }

        // PUT /api/readers/{id}
        // Оновлення даних читача — доступно лише Librarian або Admin
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Librarian,Admin")]
        [ProducesResponseType(typeof(ReaderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateReaderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var reader = await _readerService.ReadAsync(id);
            if (reader == null)
            {
                return NotFound(new { message = $"Читача з ідентифікатором '{id}' не знайдено для оновлення." });
            }

            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            var success = await _readerService.UpdateAsync(reader);
            if (!success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не вдалося оновити читача в базі даних." });
            }

            var resultDto = new ReaderDto
            {
                Id = reader.Id,
                FullName = reader.FullName,
                Email = reader.Email
            };

            return Ok(resultDto);
        }

        // DELETE /api/readers/{id}
        // Видалення читача — доступно лише Admin
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var reader = await _readerService.ReadAsync(id);
            if (reader == null)
            {
                return NotFound(new { message = $"Читача з ідентифікатором '{id}' не знайдено для видалення." });
            }

            var success = await _readerService.RemoveAsync(reader);
            if (!success)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Не вдалося видалити читача з бази даних." });
            }

            return NoContent();
        }
    }
}
