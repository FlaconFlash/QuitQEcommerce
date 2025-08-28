// QuitQEcommerce.Repositories/RepositoryDB.cs
using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using System.Linq;

namespace QuitQEcommerce.Repositories
{
    public class RepositoryDB<T, K> : IRepositoryDB<T, K> where T : class
    {
        private readonly QuitQEcomContext _context;
        private readonly DbSet<T> _dbSet;

        public RepositoryDB(QuitQEcomContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> Add(T item)
        {
            _dbSet.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        // Corrected Delete method for single keys
        public async Task<T> Delete(K key)
        {
            var item = await _dbSet.FindAsync(key);
            if (item != null)
            {
                _dbSet.Remove(item);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear(); // Detach the entity
            }
            return item;
        }

        // New Delete method for composite keys
        public async Task<T?> Delete(object[] keyValues)
        {
            var item = await _dbSet.FindAsync(keyValues);
            if (item != null)
            {
                _dbSet.Remove(item);
                await _context.SaveChangesAsync();
                _context.ChangeTracker.Clear();
            }
            return item;
        }

        public async Task<T> Get(K key)
        {
            return await _dbSet.FindAsync(key);
        }

        public async Task<ICollection<T>> GetAll()
        {
            return await _dbSet.ToListAsync();
        }

        public IQueryable<T> GetQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<T> Update(T item)
        {
            _dbSet.Update(item);
            await _context.SaveChangesAsync();
            return item;
        }
    }
}