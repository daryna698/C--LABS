using System.ComponentModel.DataAnnotations;
using ThemisAppeal.Domain.Enums;

namespace ThemisAppeal.Domain.Entities
{
    public abstract class User : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } // ПІБ

        [Required]
        [MaxLength(50)]
        public string Login { get; set; }

        [Required]
        public string PasswordHash { get; set; } // Паролі зберігаємо хешованими!

        public string Phone { get; set; }
        public UserRole Role { get; set; }
    }

    public class Judge : User
    {
        public CaseType Specialization { get; set; } // Кримінал чи Цивільне
        public int CabinetNumber { get; set; }
        public int ExperienceYears { get; set; }

        public virtual ICollection<LegalCase> Cases { get; set; } = new List<LegalCase>();
    }

    public class Secretary : User
    {
        // Секретар може бути закріплений за суддею (nullable, бо може бути загальним)
        public int? AssignedJudgeId { get; set; }
        public virtual Judge AssignedJudge { get; set; }
    }

    public class Admin : User
    {
        // Адмін просто має доступ до всього, додаткових полів поки не треба
    }
}