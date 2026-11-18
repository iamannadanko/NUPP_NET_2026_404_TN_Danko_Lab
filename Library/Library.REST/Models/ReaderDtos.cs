using System;
using System.ComponentModel.DataAnnotations;

namespace Library.REST.Models
{
    // DTO для читання даних про читача
    public class ReaderDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    // DTO для створення нового читача
    public class CreateReaderDto
    {
        [Required(ErrorMessage = "ПІБ читача є обов'язковим")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "ПІБ повинно містити від 2 до 150 символів")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        [StringLength(100, ErrorMessage = "Email не повинен перевищувати 100 символів")]
        public string Email { get; set; } = string.Empty;
    }

    // DTO для оновлення читача
    public class UpdateReaderDto
    {
        [Required(ErrorMessage = "ПІБ читача є обов'язковим")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "ПІБ повинно містити від 2 до 150 символів")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        [StringLength(100, ErrorMessage = "Email не повинен перевищувати 100 символів")]
        public string Email { get; set; } = string.Empty;
    }
}
