using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class SubstitutionRepository : BaseRepository<Substitution>, ISubstitutionRepository
    {
        public SubstitutionRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Substitution> GetAll()
        {
            return _context.Substitutions
                .Include(s => s.OriginalTeacher)    // Кого заміняють
                .Include(s => s.SubstituteTeacher)  // Хто заміняє
                .ToList();
        }
    }
}