using QuitQEcommerce.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface ISellerRepository : IRepositoryDB<Seller, int>
    {
        Task<Seller?> GetSellerByEmail(string email);
        Task<Seller?> GetSellerByName(string name);
        Task<ICollection<Seller>> GetAllSellers(); // NEW: method to get all sellers
    }
}
