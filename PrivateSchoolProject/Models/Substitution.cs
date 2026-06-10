using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Substitution
    {
        [Key]
        public int SubstitutionID { get; set; }
        public DateTime Date { get; set; }

        public int LessonID { get; set; }
        [ForeignKey("LessonID")]
        public virtual Lesson Lesson { get; set; }

        public int OriginalTeacherID { get; set; }
        [ForeignKey("OriginalTeacherID")]
        public virtual Teacher OriginalTeacher { get; set; }

        public int SubstituteTeacherID { get; set; }
        [ForeignKey("SubstituteTeacherID")]
        public virtual Teacher SubstituteTeacher { get; set; }
    }
}