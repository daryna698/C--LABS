using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Repositories.Interfaces
{
    public interface IStudentRepository : IRepository<Student>
    {
        // Тут ТІЛЬКИ методи, що стосуються бази даних
        // Ніяких GetStudentRatings тут бути не повинно!
        IEnumerable<Student> GetStudentsByClass(int classId);
    }
}