using System.ComponentModel.DataAnnotations;

namespace ThemisAppeal.Domain.Entities
{
    public class Courtroom : BaseEntity
    {
        [Required]
        public string Name { get; set; } // "Зал №1 (Синій)"
        public int Capacity { get; set; }
        public bool HasVideoConference { get; set; }
    }

    public class LegislationReference : BaseEntity
    {
        public string ArticleNumber { get; set; } // "ст. 115 ККУ"
        public string ShortText { get; set; }
    }

    public class AuditLog : BaseEntity
    {
        public int? UserId { get; set; } // Хто зробив (nullable, якщо системна подія)
        public string Action { get; set; } // "Видалив справу", "Ввійшов у систему"
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
    public class FeeTransaction : BaseEntity
    {
        public decimal Amount { get; set; } // Сума
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PayerName { get; set; } // Хто платив
        public string ReceiptNumber { get; set; } // Номер квитанції

        // Зв'язок зі справою (за яку справу платили)
        public int LegalCaseId { get; set; }
        public virtual LegalCase LegalCase { get; set; }
    }
}