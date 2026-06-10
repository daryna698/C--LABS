using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IAssessmentService
    {
        IEnumerable<Assessment> GetAllAssessments();
        void CreateAssessment(Assessment assessment);
        void UpdateAssessment(Assessment assessment);
        void DeleteAssessment(int id);
    }
}