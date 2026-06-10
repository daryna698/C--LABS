using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class StudentEvent
    {
        // Складений ключ (налаштуємо в DbContext)
        public int StudentID { get; set; }
        [ForeignKey("StudentID")]
        public virtual Student Student { get; set; }

        public int EventID { get; set; }
        [ForeignKey("EventID")]
        public virtual Event Event { get; set; }
    }
}