using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _gradeRepository;

        public GradeService(IGradeRepository gradeRepository)
        {
            _gradeRepository = gradeRepository;
        }

        public IEnumerable<Grade> GetAllGrades()
        {
            return _gradeRepository.GetAll();
        }

        public void AddGrade(Grade grade)
        {
            // Тут можна додати перевірку (наприклад, оцінка від 1 до 12)
            if (grade.Score < 1 || grade.Score > 12)
            {
                // throw new ArgumentException("Оцінка має бути від 1 до 12");
            }
            _gradeRepository.Add(grade);
        }

        public void UpdateGrade(Grade grade)
        {
            _gradeRepository.Update(grade);
        }

        public void RemoveGrade(int id)
        {
            _gradeRepository.Delete(id);
        }
    }
}