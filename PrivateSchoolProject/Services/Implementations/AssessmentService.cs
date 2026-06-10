using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class AssessmentService : IAssessmentService
    {
        private readonly IAssessmentRepository _assessmentRepository;

        public AssessmentService(IAssessmentRepository assessmentRepository)
        {
            _assessmentRepository = assessmentRepository;
        }

        public IEnumerable<Assessment> GetAllAssessments()
        {
            return _assessmentRepository.GetAll();
        }

        public void CreateAssessment(Assessment assessment)
        {
            _assessmentRepository.Add(assessment);
        }

        public void UpdateAssessment(Assessment assessment)
        {
            _assessmentRepository.Update(assessment);
        }

        public void DeleteAssessment(int id)
        {
            _assessmentRepository.Delete(id);
        }
    }
}