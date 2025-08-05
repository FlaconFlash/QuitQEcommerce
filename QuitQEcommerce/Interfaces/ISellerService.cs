using QuitQEcommerce.Models.DTOs.Seller;

namespace QuitQEcommerce.Interfaces
{
    public interface ISellerService
    {
        Task<SellerProfileDTO> GetSellerProfile(int sellerId);
        Task<SellerProfileDTO> UpdateSellerProfile(UpdateSellerDTO sellerDTO);
        Task<bool> DeleteSeller(int sellerId);
        // Additional methods as needed
    }
}
