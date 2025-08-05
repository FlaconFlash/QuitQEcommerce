using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface ICartRepository : IRepositoryDB<Cart, int>
    {
        Task<Cart?> GetCartItemByUserIdAndProductId(int userId, int productId);
        Task<ICollection<Cart>> GetCartByUserId(int userId);
    }
}
