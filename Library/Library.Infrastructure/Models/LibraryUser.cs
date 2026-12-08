using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Models
{
    /// <summary>
    /// Модель користувача для системи ASP.NET Core Identity в бібліотеці.
    /// Наслідується від IdentityUser, надаючи базові функції аутентифікації та авторизації.
    /// </summary>
    public class LibraryUser : IdentityUser
    {
        /// <summary>
        /// Повне ім'я користувача
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Дата реєстрації користувача
        /// </summary>
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Статус активності користувача
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Дата останнього входу
        /// </summary>
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Список Id запозичених книг
        /// </summary>
        public List<Guid> BorrowedBookIds { get; set; } = new();

        /// <summary>
        /// Історія запозичень
        /// </summary>
        public List<Guid> BorrowHistory { get; set; } = new();
    }
}
