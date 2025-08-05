// QuitQEcommerce.Interfaces/IRepositoryDB.cs
using System.Linq; // Ensure this is present

namespace QuitQEcommerce.Interfaces
{
    public interface IRepositoryDB<T, K> where T : class
    {
        Task<T> Add(T item);
        Task<T> Get(K key);
        Task<T> Update(T item);
        Task<T> Delete(K key);
        Task<ICollection<T>> GetAll(); // Keep this for compatibility if used elsewhere
        IQueryable<T> GetQueryable(); // New method for flexible querying
    }
}