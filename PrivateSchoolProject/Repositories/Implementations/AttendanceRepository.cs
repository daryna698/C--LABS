using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class AttendanceRepository : BaseRepository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Attendance> GetAll()
        {
            return _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Lesson)
                    .ThenInclude(l => l.Subject) // Щоб бачити предмет пропущеного уроку
                .ToList();
        }
    }
}