using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class CartRepository : RepositoryDB<Cart, int>, ICartRepository
    {
        private readonly QuitQEcomContext _context;
        public CartRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Cart?> GetCartItemByUserIdAndProductId(int userId, int productId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);
        }

        public async Task<ICollection<Cart>> GetCartByUserId(int userId)
        {
            return await _context.Carts
                .Where(c => c.UserId == userId)
                .Include(c => c.Product) // Include product details for cart items
                .Include(c => c.CartDetails) // Include cart details for price
                .ToListAsync();
        }

        public async Task<Cart?> Get(int key)
        {
            return await _context.Carts
                .Include(c => c.Product)
                .Include(c => c.User)
                .Include(c => c.CartDetails)
                .FirstOrDefaultAsync(c => c.CartId == key);
        }
    }
}
