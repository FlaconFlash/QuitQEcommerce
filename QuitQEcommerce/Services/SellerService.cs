using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Seller;

namespace QuitQEcommerce.Services
{
    public class SellerService : ISellerService
    {
        private readonly ISellerRepository _sellerRepository;
        private readonly IMapper _mapper;

        public SellerService(ISellerRepository sellerRepository, IMapper mapper)
        {
            _sellerRepository = sellerRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteSeller(int sellerId)
        {
            var seller = await _sellerRepository.Delete(sellerId);
            if (seller == null)
            {
                throw new NoSuchEntityException($"Seller with ID {sellerId} not found.");
            }
            return true;
        }

        public async Task<SellerProfileDTO> GetSellerProfile(int sellerId)
        {
            var seller = await _sellerRepository.Get(sellerId);
            if (seller == null)
            {
                throw new NoSuchEntityException($"Seller with ID {sellerId} not found.");
            }
            return _mapper.Map<SellerProfileDTO>(seller);
        }

        public async Task<SellerProfileDTO> UpdateSellerProfile(UpdateSellerDTO sellerDTO)
        {
            var seller = await _sellerRepository.Get(sellerDTO.SellerId);
            if (seller == null)
            {
                throw new NoSuchEntityException($"Seller with ID {sellerDTO.SellerId} not found.");
            }

            // Map DTO to existing entity, only updating non-null properties
            _mapper.Map(sellerDTO, seller);

            var updatedSeller = await _sellerRepository.Update(seller);
            if (updatedSeller == null)
            {
                throw new Exception("Failed to update seller profile.");
            }
            return _mapper.Map<SellerProfileDTO>(updatedSeller);
        }
    }

}
