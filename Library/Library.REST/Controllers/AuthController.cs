using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Library.Infrastructure.Models;

namespace Library.REST.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<LibraryUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(UserManager<LibraryUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET /api/auth/roles — публічний список доступних ролей у системі
        [HttpGet("roles")]
        [AllowAnonymous]
        public IActionResult GetRoles()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return Ok(new { roles });
        }

        // GET /api/auth/me — інформація про поточного авторизованого користувача та його ролі
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Користувача не знайдено." });
            }

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new
            {
                user.Id,
                user.Email,
                user.FullName,
                user.RegistrationDate,
                user.IsActive,
                Roles = roles
            });
        }

        // POST /api/auth/assign-role — призначення ролі користувачу (доступно лише Admin)
        [HttpPost("assign-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return NotFound(new { message = $"Користувача з email '{dto.Email}' не знайдено." });
            }

            if (!await _roleManager.RoleExistsAsync(dto.Role))
            {
                return BadRequest(new { message = $"Роль '{dto.Role}' не існує. Доступні ролі: User, Librarian, Admin." });
            }

            if (await _userManager.IsInRoleAsync(user, dto.Role))
            {
                return Ok(new { message = $"Користувач '{dto.Email}' вже має роль '{dto.Role}'." });
            }

            var result = await _userManager.AddToRoleAsync(user, dto.Role);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok(new { message = $"Користувачу '{dto.Email}' успішно призначено роль '{dto.Role}'." });
        }
    }

    public class AssignRoleDto
    {
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
    }
}
