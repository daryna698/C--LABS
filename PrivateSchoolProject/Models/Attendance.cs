using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Attendance
    {
        [Key]
        public int AttendanceID { get; set; }
        public string Status { get; set; } // "Присутній", "Відсутній", "Запізнився"
        public string Reason { get; set; } // "Без пояснень"

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public virtual Student Student { get; set; }

        public int LessonID { get; set; }
        [ForeignKey("LessonID")]
        public virtual Lesson Lesson { get; set; }
    }
}