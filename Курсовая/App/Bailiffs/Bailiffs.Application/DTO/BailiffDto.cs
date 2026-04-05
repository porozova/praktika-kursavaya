using System.ComponentModel.DataAnnotations;

namespace Bailiffs.Application.DTO
{
    public class BailiffDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Rank { get; set; }
        public string? Department { get; set; }
        public bool? IsActive { get; set; }
    }

    public class BailiffCreateUpdateDto
    {
        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Звание не должно превышать 50 символов")]
        public string? Rank { get; set; }

        [StringLength(100, ErrorMessage = "Отдел не должен превышать 100 символов")]
        public string? Department { get; set; }

        public bool? IsActive { get; set; }
    }

    public class BailiffEditDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
        public string Name { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Звание не должно превышать 50 символов")]
        public string? Rank { get; set; }

        [StringLength(100, ErrorMessage = "Отдел не должен превышать 100 символов")]
        public string? Department { get; set; }

        public bool? IsActive { get; set; }
    }
}

