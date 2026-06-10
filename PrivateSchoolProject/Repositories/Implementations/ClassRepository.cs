using Microsoft.EntityFrameworkCore; // Не забудь цей using для Include!
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class ClassRepository : BaseRepository<Class>, IClassRepository
    {
        public ClassRepository(SchoolDbContext context) : base(context)
        {
        }

        public override IEnumerable<Class> GetAll()
        {
            // Підтягуємо класного керівника, щоб показати його ім'я в таблиці
            return _context.Classes
                .Include(c => c.MainTeacher)
                .ToList();
        }
    }
}