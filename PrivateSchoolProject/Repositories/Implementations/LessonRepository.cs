using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class LessonRepository : BaseRepository<Lesson>, ILessonRepository
    {
        public LessonRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Lesson> GetAll()
        {
            return _context.Lessons
                .Include(l => l.Subject) // Предмет
                .Include(l => l.Class)   // Клас (5-А)
                .Include(l => l.Teacher) // Вчитель
                .ToList();
        }
    }
}