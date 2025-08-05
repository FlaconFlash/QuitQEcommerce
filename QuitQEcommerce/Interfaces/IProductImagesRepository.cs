using QuitQEcommerce.Models;

namespace QuitQEcommerce.Interfaces
{
    public interface IProductImagesRepository : IRepositoryDB<ProductImages, int>
    {
        Task<ICollection<ProductImages>> GetImagesByProductId(int productId);
    }
}
