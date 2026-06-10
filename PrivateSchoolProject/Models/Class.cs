using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Class
    {
        [Key]
        public int ClassID { get; set; }
        public string ClassName { get; set; } // "7-Б"

        public int MainTeacherID { get; set; }
        [ForeignKey("MainTeacherID")]
        public virtual Teacher MainTeacher { get; set; }

        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}