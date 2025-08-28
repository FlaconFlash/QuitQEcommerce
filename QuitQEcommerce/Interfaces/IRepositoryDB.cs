// QuitQEcommerce.Interfaces/IRepositoryDB.cs
using System.Linq;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface IRepositoryDB<T, K> where T : class
    {
        Task<T> Add(T item);
        Task<T> Get(K key);
        Task<T> Update(T item);
        Task<T> Delete(K key);
        Task<T?> Delete(object[] keyValues); // Add this new method
        Task<ICollection<T>> GetAll();
        IQueryable<T> GetQueryable();
    }
}