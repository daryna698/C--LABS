using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public IEnumerable<Subject> GetAllSubjects()
        {
            return _subjectRepository.GetAll();
        }

        public void AddSubject(Subject subject)
        {
            if (string.IsNullOrWhiteSpace(subject.SubjectName))
                throw new ArgumentException("Назва предмету обов'язкова.");

            _subjectRepository.Add(subject);
        }

        public void UpdateSubject(Subject subject)
        {
            _subjectRepository.Update(subject);
        }

        public void RemoveSubject(int id)
        {
            _subjectRepository.Delete(id);
        }
    }
}