using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IParentService
    {
        IEnumerable<Parent> GetAllParents();
        void RegisterParent(Parent parent);
        void UpdateParent(Parent parent);
        void RemoveParent(int id);
    }
}