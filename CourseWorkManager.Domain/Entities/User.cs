using System.ComponentModel.DataAnnotations;

namespace CourseWorkManager.Entities
{
    // Ролі користувачів (щоб програма знала, хто є хто)
    public enum UserRole
    {
        Admin = 0,
        Teacher = 1,
        Student = 2
    }

    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } // Наприклад: "Петренко Петро"

        [Required]
        public string Login { get; set; }

        [Required]
        public string Password { get; set; } // У реальності треба хешувати, але для курсової піде текстом

        public UserRole Role { get; set; }

        // Поле тільки для студентів (група)
        public string? GroupName { get; set; }
        public TeacherDetail? TeacherDetail { get; set; }
        public StudentDetail? StudentDetail { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; }
    }
}