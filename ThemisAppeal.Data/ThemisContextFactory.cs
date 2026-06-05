using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ThemisAppeal.Data
{
    public class ThemisContextFactory : IDesignTimeDbContextFactory<ThemisContext>
    {
        public ThemisContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ThemisContext>();

            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ThemisAppealDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new ThemisContext(optionsBuilder.Options);
        }
    }
}