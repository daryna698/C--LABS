using Microsoft.EntityFrameworkCore;
using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class StudentRepository : BaseRepository<Student>, IStudentRepository
    {
        public StudentRepository(SchoolDbContext context) : base(context) { }

        public override IEnumerable<Student> GetAll()
        {
            return _context.Students
                .Include(s => s.Class)  // Клас
                .Include(s => s.Grades) // <--- ВАЖЛИВО: Оцінки для рейтингу
                .ToList();
        }

        public IEnumerable<Student> GetStudentsByClass(int classId)
        {
            return _context.Students
                .Where(s => s.Class.ClassID == classId)
                .Include(s => s.Class)
                .ToList();
        }
    }
}