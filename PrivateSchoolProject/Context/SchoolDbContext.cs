using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Models;

namespace PrivateSchoolProject.Context
{
    public class SchoolDbContext : DbContext
    {
        // НАЛАШТУВАННЯ ПІДКЛЮЧЕННЯ
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=SchoolDB_Start1;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<StudentEvent> StudentEvents { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Substitution> Substitutions { get; set; }

        // 3. НАЛАШТУВАННЯ ЗВ'ЯЗКІВ
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Class>()
        .HasOne(c => c.MainTeacher)
        .WithMany(t => t.ManagedClasses)
        .HasForeignKey(c => c.MainTeacherID)
        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Student>()
        .Property(s => s.PersonalCardInfo)
        .IsRequired(false);


            modelBuilder.Entity<Lesson>()
        .HasOne(l => l.Teacher)
        .WithMany(t => t.Lessons)
        .HasForeignKey(l => l.TeacherID)
        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentEvent>()
        .HasKey(se => new { se.StudentID, se.EventID }); //зв'язок багато до багатьох між студентом
                                                         //та подіями ця таблиця є проміжною

            modelBuilder.Entity<StudentEvent>()
                .HasOne(se => se.Student)
                .WithMany(s => s.StudentEvents)
                .HasForeignKey(se => se.StudentID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Grade>()
        .HasOne(g => g.Student)
        .WithMany(s => s.Grades)
        .HasForeignKey(g => g.StudentID)
        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Attendance>()
        .HasOne(a => a.Student)
        .WithMany(s => s.Attendances)
        .HasForeignKey(a => a.StudentID)
        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Lesson)
                .WithMany(l => l.Attendances)
                .HasForeignKey(a => a.LessonID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Substitution>()
        .HasOne(s => s.OriginalTeacher)
        .WithMany(t => t.SubstitutionsAsOriginal)
        .HasForeignKey(s => s.OriginalTeacherID)
        .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Substitution>()
                .HasOne(s => s.SubstituteTeacher)
                .WithMany(t => t.SubstitutionsAsSubstitute)
                .HasForeignKey(s => s.SubstituteTeacherID)
                .OnDelete(DeleteBehavior.NoAction);
    }
    }
}