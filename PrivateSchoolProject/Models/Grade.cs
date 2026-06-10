using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Grade
    {
        [Key]
        public int GradeID { get; set; }
        public int Score { get; set; }
        public string Comment { get; set; }

        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public virtual Student Student { get; set; }

        public int AssessmentID { get; set; }
        [ForeignKey("AssessmentID")]
        public virtual Assessment Assessment { get; set; }
    }
}