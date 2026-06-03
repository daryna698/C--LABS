using CourseWorkManager.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseWorkManager.Domain
{
    public class CourseWork
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Description { get; set; } 

        public DateTime? Deadline { get; set; }

        public int TeacherId { get; set; }
        [ForeignKey("TeacherId")]
        public virtual User Teacher { get; set; }

        public int? StudentId { get; set; }
        [ForeignKey("StudentId")]
        public virtual User? Student { get; set; }

        public string Status { get; set; } = "Вільна";

        public string? FilePath { get; set; }

        public DateTime? SubmissionDate { get; set; }

        public int? Grade { get; set; }

        public string? TeacherComment { get; set; }
        public int? StatusId { get; set; }
        public CourseWorkStatus? CourseWorkStatus { get; set; }

        public List<WorkStage> Stages { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}