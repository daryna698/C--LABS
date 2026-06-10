using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class GradeRepository : BaseRepository<Grade>, IGradeRepository
    {
        public GradeRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Grade> GetAll()
        {
            return _context.Grades
                .Include(g => g.Student)                    // Ім'я учня
                .Include(g => g.Assessment)                 // Назва роботи
                    .ThenInclude(a => a.Subject)            // Назва предмету
                .ToList();
        }
    }
}