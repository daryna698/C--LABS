using System;
using System.ComponentModel.DataAnnotations;

namespace PrivateSchoolProject.Models
{
    public class Assessment
    {
        [Key]
        public int AssessmentID { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public DateTime Deadline { get; set; }
        public string VersionInfo { get; set; }

        // Зв'язок з предметом
        public int SubjectID { get; set; }
        public virtual Subject Subject { get; set; }

        // === НОВЕ: Зв'язок з класом ===
        public int? ClassID { get; set; }       // Може бути пустим, якщо завдання загальне
        public virtual Class Class { get; set; }
    }
}