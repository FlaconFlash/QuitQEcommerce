using QuitQEcommerce.Models.DTOs.Seller;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuitQEcommerce.Interfaces
{
    public interface ISellerService
    {
        Task<SellerProfileDTO> GetSellerProfile(int sellerId);
        Task<SellerProfileDTO> UpdateSellerProfile(UpdateSellerDTO sellerDTO);
        Task<bool> DeleteSeller(int sellerId);
        Task<ICollection<SellerProfileDTO>> GetAllSellers(); // NEW: get all sellers
    }
}