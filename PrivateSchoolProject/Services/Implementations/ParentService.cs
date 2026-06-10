using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class ParentService : IParentService
    {
        private readonly IParentRepository _parentRepository;

        public ParentService(IParentRepository parentRepository)
        {
            _parentRepository = parentRepository;
        }

        public IEnumerable<Parent> GetAllParents()
        {
            return _parentRepository.GetAll();
        }

        public void RegisterParent(Parent parent)
        {
            if (string.IsNullOrWhiteSpace(parent.FullName))
                throw new ArgumentException("ПІБ батьків обов'язкове.");

            _parentRepository.Add(parent);
        }

        public void UpdateParent(Parent parent)
        {
            _parentRepository.Update(parent);
        }

        public void RemoveParent(int id)
        {
            _parentRepository.Delete(id);
        }
    }
}