using System.ComponentModel.DataAnnotations;

namespace Bailiffs.Application.DTO
{
    public class DebtorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string? Passport { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public bool? IsActive { get; set; }
    }

    public class DebtorCreateUpdateDto
    {
        [Required(ErrorMessage = "ФИО обязательно")]
        [StringLength(100, ErrorMessage = "ФИО не должно превышать 100 символов")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Паспорт не должен превышать 20 символов")]
        public string? Passport { get; set; }

        public string? Address { get; set; }

        [StringLength(20, ErrorMessage = "Телефон не должен превышать 20 символов")]
        public string? Phone { get; set; }

        public bool? IsActive { get; set; }
    }

    public class DebtorEditDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно")]
        [StringLength(100, ErrorMessage = "ФИО не должно превышать 100 символов")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "Паспорт не должен превышать 20 символов")]
        public string? Passport { get; set; }

        public string? Address { get; set; }

        [StringLength(20, ErrorMessage = "Телефон не должен превышать 20 символов")]
        public string? Phone { get; set; }

        public bool? IsActive { get; set; }
    }
}

