using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThemisAppeal.Domain.Entities
{
    public enum HearingStatus
    {
        Scheduled,  // Заплановано
        Held,       // Відбулося
        Cancelled,  // Скасовано
        Postponed   // Перенесено
    }

    public class Hearing : BaseEntity
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // Ось це поле, яке викликало питання:
        public HearingStatus Status { get; set; }

        public string Result { get; set; }

        public int CourtroomId { get; set; }
        [ForeignKey("CourtroomId")]
        public virtual Courtroom Courtroom { get; set; }

        public int LegalCaseId { get; set; }
        [ForeignKey("LegalCaseId")]
        public virtual LegalCase LegalCase { get; set; }
    }

    public class Document : BaseEntity
    {
        [Required] public string Title { get; set; }
        [Required] public string FilePath { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.Now;
        public string DocumentType { get; set; }
        public int LegalCaseId { get; set; }
        [ForeignKey("LegalCaseId")] public virtual LegalCase LegalCase { get; set; }
    }

    public class Decision : BaseEntity
    {
        [Required] public string Description { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string DecisionType { get; set; }
        public int LegalCaseId { get; set; }
        [ForeignKey("LegalCaseId")] public virtual LegalCase LegalCase { get; set; }
    }

    public class AppealRequest : BaseEntity
    {
        public string Reason { get; set; }
        public DateTime SubmissionDate { get; set; } = DateTime.Now;
        public bool FilingFeePaid { get; set; }
        public int TargetCaseId { get; set; }
        [ForeignKey("TargetCaseId")] public virtual LegalCase TargetCase { get; set; }
    }
}