using System.Linq.Expressions; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ThemisAppeal.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);

        Task<IEnumerable<T>> Find(Expression<Func<T, bool>> predicate);

        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}