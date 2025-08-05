using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface ISellerRepository : IRepositoryDB<Seller, int>
    {
        // Add any seller-specific repository methods here if needed
        Task<Seller?> GetSellerByEmail(string email);
        Task<Seller?> GetSellerByName(string name);
    }
}
