using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class SubstitutionService : ISubstitutionService
    {
        private readonly ISubstitutionRepository _substitutionRepository;

        public SubstitutionService(ISubstitutionRepository substitutionRepository)
        {
            _substitutionRepository = substitutionRepository;
        }

        public IEnumerable<Substitution> GetAllSubstitutions()
        {
            return _substitutionRepository.GetAll();
        }

        public void AddSubstitution(Substitution sub)
        {
            _substitutionRepository.Add(sub);
        }

        public void UpdateSubstitution(Substitution sub)
        {
            _substitutionRepository.Update(sub);
        }

        public void RemoveSubstitution(int id)
        {
            _substitutionRepository.Delete(id);
        }
    }
}