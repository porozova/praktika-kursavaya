using System.ComponentModel.DataAnnotations;

namespace Bailiffs.Application.DTO
{
    public class EnforcementActionDto
    {
        public int Id { get; set; }
        public string Case { get; set; }
        public string ActionDate { get; set; }
        public string ActionType { get; set; }
        public string? Description { get; set; }
        public string? Result { get; set; }
    }

    public class EnforcementActionCreateUpdateDto
    {
        [Required(ErrorMessage = "Исполнительное производство обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID исполнительного производства")]
        public int CaseId { get; set; }

        [Required(ErrorMessage = "Дата действия обязательна")]
        public DateOnly ActionDate { get; set; }

        [Required(ErrorMessage = "Тип действия обязателен")]
        [StringLength(100, ErrorMessage = "Тип действия не должен превышать 100 символов")]
        public string ActionType { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Result { get; set; }
    }

    public class EnforcementActionEditDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Исполнительное производство обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID исполнительного производства")]
        public int CaseId { get; set; }

        [Required(ErrorMessage = "Дата действия обязательна")]
        public DateOnly ActionDate { get; set; }

        [Required(ErrorMessage = "Тип действия обязателен")]
        [StringLength(100, ErrorMessage = "Тип действия не должен превышать 100 символов")]
        public string ActionType { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Result { get; set; }
    }
}

