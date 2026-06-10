using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAllStudents();
        void RegisterStudent(Student student);
        Student GetStudentDetails(int id);
        void UpdateStudent(Student student);
        void ExpelStudent(int id);

        // Ось тут має бути цей метод
        IEnumerable<StudentRating> GetStudentRatings();
        IEnumerable<Student> FindStudents(string name);
    }
}