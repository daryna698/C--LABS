using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class AssessmentRepository : BaseRepository<Assessment>, IAssessmentRepository
    {
        public AssessmentRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Assessment> GetAll()
        {
            return _context.Assessments
                .Include(a => a.Subject) // Щоб бачити назву предмету
                .ToList();
        }
    }
}