using System.ComponentModel.DataAnnotations;

namespace Bailiffs.Application.DTO
{
    public class EnforcementCaseDto
    {
        public int Id { get; set; }
        public string Debtor { get; set; }
        public string Bailiff { get; set; }
        public string CaseNumber { get; set; }
        public string CaseDate { get; set; }
        public decimal DebtAmount { get; set; }
        public string? Status { get; set; }
    }

    public class EnforcementCaseCreateUpdateDto
    {
        [Required(ErrorMessage = "Должник обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID должника")]
        public int DebtorId { get; set; }

        [Required(ErrorMessage = "Судебный пристав обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID судебного пристава")]
        public int BailiffId { get; set; }

        [Required(ErrorMessage = "Номер дела обязателен")]
        [StringLength(50, ErrorMessage = "Номер дела не должен превышать 50 символов")]
        public string CaseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата дела обязательна")]
        public DateOnly CaseDate { get; set; }

        [Required(ErrorMessage = "Сумма долга обязательна")]
        [Range(0, double.MaxValue, ErrorMessage = "Сумма долга не может быть отрицательной")]
        public decimal DebtAmount { get; set; }

        [StringLength(50, ErrorMessage = "Статус не должен превышать 50 символов")]
        public string? Status { get; set; }
    }

    public class EnforcementCaseEditDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Должник обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID должника")]
        public int DebtorId { get; set; }

        [Required(ErrorMessage = "Судебный пристав обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "Неверный ID судебного пристава")]
        public int BailiffId { get; set; }

        [Required(ErrorMessage = "Номер дела обязателен")]
        [StringLength(50, ErrorMessage = "Номер дела не должен превышать 50 символов")]
        public string CaseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата дела обязательна")]
        public DateOnly CaseDate { get; set; }

        [Required(ErrorMessage = "Сумма долга обязательна")]
        [Range(0, double.MaxValue, ErrorMessage = "Сумма долга не может быть отрицательной")]
        public decimal DebtAmount { get; set; }

        [StringLength(50, ErrorMessage = "Статус не должен превышать 50 символов")]
        public string? Status { get; set; }
    }
}

