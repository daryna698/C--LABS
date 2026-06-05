using Microsoft.EntityFrameworkCore;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Domain.Enums;

namespace ThemisAppeal.Data
{
    public class ThemisContext : DbContext
    {
        // 1. КОНСТРУКТОРИ
        public ThemisContext(DbContextOptions<ThemisContext> options) : base(options)
        {
        }

        public ThemisContext()
        {
        }

        // 2. ТАБЛИЦІ (DbSet)
        public DbSet<User> Users { get; set; }
        public DbSet<Judge> Judges { get; set; }
        public DbSet<Secretary> Secretaries { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<LegalCase> LegalCases { get; set; }
        public DbSet<CaseCategory> CaseCategories { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<CaseSide> CaseSides { get; set; }

        // !!! ТУТ БУВ ДУБЛІКАТ, Я ЗАЛИШИВ ТІЛЬКИ ОДИН РЯДОК !!!
        public DbSet<Hearing> Hearings { get; set; }

        public DbSet<Document> Documents { get; set; }
        public DbSet<Decision> Decisions { get; set; }
        public DbSet<AppealRequest> AppealRequests { get; set; }

        public DbSet<Courtroom> Courtrooms { get; set; }
        public DbSet<LegislationReference> LegislationReferences { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<FeeTransaction> FeeTransactions { get; set; }

        // 3. НАЛАШТУВАННЯ
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Налаштування ієрархії User
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("UserType")
                .HasValue<Admin>("Admin")
                .HasValue<Judge>("Judge")
                .HasValue<Secretary>("Secretary");

            // Cascade delete
            modelBuilder.Entity<CaseSide>()
                .HasOne(cs => cs.LegalCase)
                .WithMany(c => c.CaseSides)
                .HasForeignKey(cs => cs.LegalCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            // PreviousCase
            modelBuilder.Entity<LegalCase>()
                .HasOne(c => c.PreviousCase)
                .WithMany()
                .HasForeignKey(c => c.PreviousCaseId)
                .OnDelete(DeleteBehavior.NoAction);

            // Decision (1 to 1)
            modelBuilder.Entity<LegalCase>()
                .HasOne(c => c.Decision)
                .WithOne(d => d.LegalCase)
                .HasForeignKey<Decision>(d => d.LegalCaseId);
        }
    }
}