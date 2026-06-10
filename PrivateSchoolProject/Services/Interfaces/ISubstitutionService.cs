using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface ISubstitutionService
    {
        IEnumerable<Substitution> GetAllSubstitutions();
        void AddSubstitution(Substitution sub);
        void UpdateSubstitution(Substitution sub);
        void RemoveSubstitution(int id);
    }
}