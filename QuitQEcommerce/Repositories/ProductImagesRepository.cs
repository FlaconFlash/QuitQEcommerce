using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Contexts;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models;

namespace QuitQEcommerce.Repositories
{
    public class ProductImagesRepository : RepositoryDB<ProductImages, int>, IProductImagesRepository
    {
        private readonly QuitQEcomContext _context;
        public ProductImagesRepository(QuitQEcomContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<ProductImages>> GetImagesByProductId(int productId)
        {
            return await _context.ProductImages.Where(pi => pi.ProductId == productId).ToListAsync();
        }
    }
}
