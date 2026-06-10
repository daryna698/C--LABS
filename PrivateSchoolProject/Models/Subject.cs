using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Subject
    {
        [Key]
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }

        public int TeacherID { get; set; }
        [ForeignKey("TeacherID")]
        public virtual Teacher MainTeacher { get; set; } // "Основний" вчитель

        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
    }
}