using System.ComponentModel.DataAnnotations;

namespace Bailiffs.Application.DTO
{
    public class DebtorPropertyDto
    {
        public int Id { get; set; }
        public string Debtor { get; set; }
        public string PropertyType { get; set; }
        public string? Description { get; set; }
        public decimal? EstimatedValue { get; set; }
        public bool? IsArrested { get; set; }
    }

    public class DebtorPropertyCreateUpdateDto
    {
        [Required(ErrorMessage = "Должник обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID должника")]
        public int DebtorId { get; set; }

        [Required(ErrorMessage = "Тип имущества обязателен")]
        [StringLength(100, ErrorMessage = "Тип имущества не должен превышать 100 символов")]
        public string PropertyType { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Оценочная стоимость не может быть отрицательной")]
        public decimal? EstimatedValue { get; set; }

        public bool? IsArrested { get; set; }
    }

    public class DebtorPropertyEditDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Должник обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID должника")]
        public int DebtorId { get; set; }

        [Required(ErrorMessage = "Тип имущества обязателен")]
        [StringLength(100, ErrorMessage = "Тип имущества не должен превышать 100 символов")]
        public string PropertyType { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Оценочная стоимость не может быть отрицательной")]
        public decimal? EstimatedValue { get; set; }

        public bool? IsArrested { get; set; }
    }
}

