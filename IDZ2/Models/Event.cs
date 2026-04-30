using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace IDZ2.Models
{
    public class Event
    {
        public Event()
        {
            Title = string.Empty;
            Description = string.Empty;
            Location = string.Empty;
            Category = string.Empty;
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "Название мероприятия обязательно")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Название должно быть от 3 до 200 символов")]
        [Display(Name = "Название мероприятия")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Описание обязательно")]
        [StringLength(1000, MinimumLength = 10, ErrorMessage = "Описание должно быть от 10 до 1000 символов")]
        [Display(Name = "Описание")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Место проведения обязательно")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Место проведения должно быть от 3 до 100 символов")]
        [Display(Name = "Место проведения")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Дата начала обязательна")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Дата и время начала")]
        [CustomValidation(typeof(Event), nameof(ValidateStartDateNotInPast))]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Дата окончания обязательна")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Дата и время окончания")]
        [CustomValidation(typeof(Event), nameof(ValidateEndDateAfterStartDate))]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Максимальное количество участников обязательно")]
        [Range(1, 10000, ErrorMessage = "Количество участников должно быть от 1 до 10 000")]
        [Display(Name = "Максимум участников")]
        public int MaxParticipants { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0, 1000000, ErrorMessage = "Цена должна быть от 0 до 1 000 000")]
        [Display(Name = "Цена (₽)")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Категория обязательна")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Категория должна быть от 2 до 50 символов")]
        [Display(Name = "Категория")]
        public string Category { get; set; }

        // --- Методы бизнес-логики ---

        [Display(Name = "Бесплатное мероприятие")]
        public bool IsFree()
        {
            return Price == 0;
        }

        // Вспомогательный метод для получения длительности мероприятия в часах
        [Display(Name = "Длительность (часов)")]
        public double GetDurationHours()
        {
            return (EndDate - StartDate).TotalHours;
        }

        // --- Кастомные валидации ---

        public static ValidationResult? ValidateStartDateNotInPast(DateTime startDate, ValidationContext context)
        {
            if (startDate < DateTime.Now)
            {
                return new ValidationResult("Дата начала не может быть в прошлом", new[] { nameof(StartDate) });
            }
            return ValidationResult.Success;
        }

        public static ValidationResult? ValidateEndDateAfterStartDate(DateTime endDate, ValidationContext context)
        {
            var instance = (Event)context.ObjectInstance;
            if (endDate <= instance.StartDate)
            {
                return new ValidationResult("Дата окончания должна быть позже даты начала", new[] { nameof(EndDate) });
            }
            return ValidationResult.Success;
        }
    }
}