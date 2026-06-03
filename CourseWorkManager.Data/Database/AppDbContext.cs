using Microsoft.EntityFrameworkCore;
using CourseWorkManager.Entities;
using CourseWorkManager.Domain;

namespace CourseWorkManager.Database
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<CourseWork> CourseWorks { get; set; }
        public DbSet<SystemLog> SystemLogs { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<ScientificDegree> ScientificDegrees { get; set; }
        public DbSet<TeacherDetail> TeacherDetails { get; set; }
        public DbSet<StudentDetail> StudentDetails { get; set; }
        public DbSet<CourseWorkStatus> CourseWorkStatuses { get; set; }
        public DbSet<WorkStage> WorkStages { get; set; }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<Review> Reviews { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Це рядок підключення до локальної бази даних Visual Studio
            // База створиться автоматично з назвою "CourseWorkDB"
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CourseWorkDB;Trusted_Connection=True;");
        }
    }
}