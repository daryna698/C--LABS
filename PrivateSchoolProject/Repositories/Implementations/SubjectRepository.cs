using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class SubjectRepository : BaseRepository<Subject>, ISubjectRepository
    {
        public SubjectRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Subject> GetAll()
        {
            return _context.Subjects
                .Include(s => s.MainTeacher) // Щоб бачити викладача
                .ToList();
        }
    }
}