using System.ComponentModel.DataAnnotations;

namespace CourseWorkManager.Entities
{
    public class Topic
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } // Назва теми

        public string Description { get; set; } // Опис завдання

        public bool IsTaken { get; set; } = false; // Чи зайнята тема
    }
}