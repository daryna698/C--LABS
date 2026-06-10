using System.Collections.Generic;

namespace PrivateSchoolProject.Repositories.Interfaces
{
    // <T> означає, що сюди можна підставити будь-яку сутність (Student, Teacher тощо)
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll(); // Отримати всі
        T GetById(int id);       // Знайти по ID
        void Add(T entity);      // Додати
        void Update(T entity);   // Оновити
        void Delete(int id);     // Видалити
    }
}