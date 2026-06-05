using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using ThemisAppeal.Domain.Enums;

namespace ThemisAppeal.Domain.Entities
{
    public class LegalCase : BaseEntity
    {
        [Required]
        public string CaseNumber { get; set; } // Унікальний номер справи
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public CaseStatus Status { get; set; }

        // Зв'язок з категорією
        public int CategoryId { get; set; }
        public virtual CaseCategory Category { get; set; }

        // Зв'язок з суддею (призначається автоматично)
        public int? JudgeId { get; set; }
        public virtual Judge Judge { get; set; }

        // АПЕЛЯЦІЙНИЙ МОМЕНТ: Посилання на попередню справу
        public int? PreviousCaseId { get; set; }
        [ForeignKey("PreviousCaseId")]
        public virtual LegalCase PreviousCase { get; set; }
        public decimal ClaimAmount { get; set; } // Сума позову (скільки хочуть відсудити)
        public decimal CourtFee { get; set; }    // Судовий збір (вартість суду)

        // Зв'язки
        public virtual ICollection<CaseSide> CaseSides { get; set; } = new List<CaseSide>();
        public virtual ICollection<Hearing> Hearings { get; set; } = new List<Hearing>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        public virtual Decision Decision { get; set; } // Один до одного (або нуль)
    }

    public class CaseCategory : BaseEntity
    {
        [Required]
        public string Name { get; set; } // "ДТП", "Розлучення"
        public CaseType Type { get; set; } // Групування (Цивільне/Кримінал)
    }

    // Людина "з вулиці"
    public class Participant : BaseEntity
    {
        [Required]
        public string FullName { get; set; }
        public string ContactInfo { get; set; } // Адреса або телефон
        public bool IsLegalEntity { get; set; } // Фізична особа чи ТОВ
    }

    // Many-to-Many: Проміжна таблиця
    public class CaseSide : BaseEntity
    {
        public int LegalCaseId { get; set; }
        public virtual LegalCase LegalCase { get; set; }

        public int ParticipantId { get; set; }
        public virtual Participant Participant { get; set; }

        public ParticipantRole Role { get; set; } // Ким виступає в цій справі
    }
}