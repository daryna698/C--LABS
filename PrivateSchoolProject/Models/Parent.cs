using System.ComponentModel.DataAnnotations;

namespace PrivateSchoolProject.Models
{
    public class Parent
    {
        [Key]
        public int ParentID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public int StudentID { get; set; }
        public virtual Student Student { get; set; }
    }
}