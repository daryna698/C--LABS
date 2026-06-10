using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface ISubjectService
    {
        IEnumerable<Subject> GetAllSubjects();
        void AddSubject(Subject subject);
        void UpdateSubject(Subject subject);
        void RemoveSubject(int id);
    }
}