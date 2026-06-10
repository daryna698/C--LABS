using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Security.Claims;

namespace PrivateSchoolProject.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }
        public string FullName { get; set; }
        public string Allergies { get; set; }
        public string MedicalNotes { get; set; }
        public string? PersonalCardInfo { get; set; }
        public string Email { get; set; }

        public int ClassID { get; set; }
        public virtual Class Class { get; set; }

        public virtual ICollection<Parent> Parents { get; set; } = new List<Parent>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
        public virtual ICollection<StudentEvent> StudentEvents { get; set; } = new List<StudentEvent>();
    }
}