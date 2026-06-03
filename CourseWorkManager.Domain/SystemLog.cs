using System;
using System.ComponentModel.DataAnnotations;

namespace CourseWorkManager.Domain
{
    public class SystemLog
    {
        [Key]
        public int Id { get; set; }

        public string UserEmail { get; set; } // Хто зробив дію (логін)

        public string Action { get; set; }    // Опис дії (напр. "Створено тему X")

        public DateTime Timestamp { get; set; } = DateTime.Now; // Час події
    }
}