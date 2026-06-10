using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class ParentRepository : BaseRepository<Parent>, IParentRepository
    {
        public ParentRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Parent> GetAll()
        {
            return _context.Parents
                .Include(p => p.Student) // Щоб бачити ім'я дитини
                .ToList();
        }
    }
}