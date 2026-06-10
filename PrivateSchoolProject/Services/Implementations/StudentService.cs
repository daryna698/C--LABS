using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq; // <--- ОБОВ'ЯЗКОВО! Без цього не працюватиме пошук і рейтинг

namespace PrivateSchoolProject.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        // Конструктор (Dependency Injection)
        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // 1. Отримати всіх
        public IEnumerable<Student> GetAllStudents()
        {
            return _studentRepository.GetAll();
        }

        // 2. Отримати одного за ID
        public Student GetStudentDetails(int id)
        {
            return _studentRepository.GetById(id);
        }

        // 3. Додати нового (Register)
        public void RegisterStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName))
            {
                throw new ArgumentException("Ім'я учня не може бути порожнім.");
            }

            // Тут можна додати інші бізнес-перевірки (наприклад, чи є такий email)
            _studentRepository.Add(student);
        }

        // 4. Оновити існуючого
        public void UpdateStudent(Student student)
        {
            if (string.IsNullOrWhiteSpace(student.FullName))
            {
                throw new ArgumentException("Ім'я не може бути порожнім");
            }

            _studentRepository.Update(student);
        }

        // 5. Видалити (Expel)
        public void ExpelStudent(int id)
        {
            _studentRepository.Delete(id);
        }

        // 6. LINQ: Розрахунок рейтингу (середній бал)
        public IEnumerable<StudentRating> GetStudentRatings()
        {
            // Отримуємо всіх студентів (Repository має підвантажити Grades через .Include)
            var students = _studentRepository.GetAll();

            var ratings = students
                // Беремо тільки тих, у кого є оцінки (щоб уникнути ділення на 0)
                .Where(s => s.Grades != null && s.Grades.Any())
                .Select(s => new StudentRating
                {
                    StudentName = s.FullName,
                    ClassName = s.Class != null ? s.Class.ClassName : "-",
                    // Рахуємо середнє арифметичне
                    AverageScore = s.Grades.Average(g => (double)g.Score)
                })
                .OrderByDescending(r => r.AverageScore) // Сортуємо від найвищого балу
                .ToList();

            return ratings;
        }

        // 7. LINQ: Пошук за іменем
        public IEnumerable<Student> FindStudents(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return GetAllStudents();
            }

            var allStudents = _studentRepository.GetAll();

            // Шукаємо входження рядка (без урахування регістру)
            return allStudents
                .Where(s => s.FullName.ToLower().Contains(name.ToLower()))
                .ToList();
        }
    }
}