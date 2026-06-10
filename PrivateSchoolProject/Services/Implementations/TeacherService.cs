using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;

        public TeacherService(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public IEnumerable<Teacher> GetAllTeachers()
        {
            return _teacherRepository.GetAll();
        }

        public Teacher GetTeacherById(int id)
        {
            return _teacherRepository.GetById(id);
        }

        public void AddTeacher(Teacher teacher)
        {
            if (string.IsNullOrWhiteSpace(teacher.FullName))
                throw new ArgumentException("Ім'я вчителя обов'язкове.");

            _teacherRepository.Add(teacher);
        }

        public void UpdateTeacher(Teacher teacher)
        {
            _teacherRepository.Update(teacher);
        }

        public void RemoveTeacher(int id)
        {
            _teacherRepository.Delete(id);
        }
    }
}