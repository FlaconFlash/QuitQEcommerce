using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Repositories
{
    public class CartDetailsRepository : RepositoryDB<CartDetails, int>, ICartDetailsRepository
    {
        private readonly QuitQEcomContext _context;
        public CartDetailsRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<CartDetails?> GetCartDetailsByCartIdAndProductId(int cartId, int productId)
        {
            return await _context.CartDetails
                .FirstOrDefaultAsync(cd => cd.CartId == cartId && cd.ProductId == productId);
        }

        public async Task<ICollection<CartDetails>> GetCartDetailsByCartId(int cartId)
        {
            return await _context.CartDetails
                .Where(cd => cd.CartId == cartId)
                .Include(cd => cd.Product)
                .ToListAsync();
        }

        public async Task<CartDetails?> Get(int key)
        {
            return await _context.CartDetails
                .Include(cd => cd.Product)
                .Include(cd => cd.Cart)
                .FirstOrDefaultAsync(cd => cd.Sino == key);
        }
    }
}
