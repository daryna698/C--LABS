using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IGradeService
    {
        IEnumerable<Grade> GetAllGrades();
        void AddGrade(Grade grade);
        void UpdateGrade(Grade grade);
        void RemoveGrade(int id);
    }
}