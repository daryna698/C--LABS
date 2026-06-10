using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrivateSchoolProject.Models
{
    public class Event
    {
        [Key]
        public int EventID { get; set; }
        public string EventName { get; set; } // "Дебати"
        public string EventType { get; set; } // "Клуб", "Екскурсія"
        public DateTime DateStart { get; set; }

        public int TeacherInChargeID { get; set; }
        [ForeignKey("TeacherInChargeID")]
        public virtual Teacher TeacherInCharge { get; set; }

        public virtual ICollection<StudentEvent> StudentEvents { get; set; } = new List<StudentEvent>();
    }
}