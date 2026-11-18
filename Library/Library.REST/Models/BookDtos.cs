using System;
using System.ComponentModel.DataAnnotations;

namespace Library.REST.Models
{
    // DTO для читання книги (повернення клієнту)
    public class BookDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public int PageCount { get; set; }
        public bool IsAvailable { get; set; }
    }

    // DTO для створення нової книги (без Id, оскільки він генерується сервером)
    public class CreateBookDto
    {
        [Required(ErrorMessage = "Назва книги є обов'язковою")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Назва повинна містити від 1 до 200 символів")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Автор є обов'язковим")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Ім'я автора повинно містити від 2 до 150 символів")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN є обов'язковим")]
        [StringLength(50, ErrorMessage = "ISBN не повинен перевищувати 50 символів")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Рік видання повинен бути в діапазоні 1000-2100")]
        public int PublicationYear { get; set; }

        [Range(1, 10000, ErrorMessage = "Кількість сторінок повинна бути від 1 до 10000")]
        public int PageCount { get; set; }
    }

    // DTO для оновлення існуючої книги
    public class UpdateBookDto
    {
        [Required(ErrorMessage = "Назва книги є обов'язковою")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Назва повинна містити від 1 до 200 символів")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Автор є обов'язковим")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Ім'я автора повинно містити від 2 до 150 символів")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN є обов'язковим")]
        [StringLength(50, ErrorMessage = "ISBN не повинен перевищувати 50 символів")]
        public string ISBN { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Рік видання повинен бути в діапазоні 1000-2100")]
        public int PublicationYear { get; set; }

        [Range(1, 10000, ErrorMessage = "Кількість сторінок повинна бути від 1 до 10000")]
        public int PageCount { get; set; }

        public bool IsAvailable { get; set; }
    }
}
