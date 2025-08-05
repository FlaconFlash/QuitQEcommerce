using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface ICartDetailsRepository : IRepositoryDB<CartDetails, int>
    {
        Task<CartDetails?> GetCartDetailsByCartIdAndProductId(int cartId, int productId);
        Task<ICollection<CartDetails>> GetCartDetailsByCartId(int cartId);
    }
}
