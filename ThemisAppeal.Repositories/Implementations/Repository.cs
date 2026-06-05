using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ThemisAppeal.Data;
using ThemisAppeal.Repositories.Interfaces;

namespace ThemisAppeal.Repositories.Implementations
{
    // 1. Використовуємо 'where T : class', щоб співпадало з Інтерфейсом
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ThemisContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(ThemisContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> Find(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public Task UpdateAsync(T entity)
        {
            // У EF Core оновлення синхронне, але для сумісності з async інтерфейсом
            // ми повертаємо завершений Task.
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }
    }
}