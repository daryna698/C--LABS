using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Lesson
    {
        [Key]
        public int LessonID { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan TimeStart { get; set; }
        public string Room { get; set; }

        public int SubjectID { get; set; }
        [ForeignKey("SubjectID")]
        public virtual Subject Subject { get; set; }

        public int TeacherID { get; set; }
        [ForeignKey("TeacherID")]
        public virtual Teacher Teacher { get; set; }

        public int ClassID { get; set; }
        [ForeignKey("ClassID")]
        public virtual Class Class { get; set; }

        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<Substitution> Substitutions { get; set; } = new List<Substitution>();
    }
}