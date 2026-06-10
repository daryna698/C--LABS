using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;

namespace PrivateSchoolProject.Models
{
    public class Teacher
    {
        [Key]
        public int TeacherID { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public virtual ICollection<Class> ManagedClasses { get; set; } = new List<Class>();
        public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<Event> EventsInCharge { get; set; } = new List<Event>();

        [InverseProperty("OriginalTeacher")]
        public virtual ICollection<Substitution> SubstitutionsAsOriginal { get; set; } = new List<Substitution>();

        [InverseProperty("SubstituteTeacher")]
        public virtual ICollection<Substitution> SubstitutionsAsSubstitute { get; set; } = new List<Substitution>();
    }
}