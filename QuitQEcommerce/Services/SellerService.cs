// QuitQEcommerce/Services/SellerService.cs
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.Seller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
            try
            {
                var seller = await _sellerRepository.Delete(sellerId);
                if (seller == null)
                {
                    throw new NoSuchEntityException($"Seller with ID {sellerId} not found.");
                }
                return true;
            }
            catch (DbUpdateException)
            {
                throw new InvalidOperationException("Cannot delete seller because they have associated products. Please delete them first.");
            }
            catch (Exception)
            {
                throw new Exception("Failed to delete seller.");
            }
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

            _mapper.Map(sellerDTO, seller);

            var updatedSeller = await _sellerRepository.Update(seller);
            if (updatedSeller == null)
            {
                throw new Exception("Failed to update seller profile.");
            }
            return _mapper.Map<SellerProfileDTO>(updatedSeller);
        }

        public async Task<ICollection<SellerProfileDTO>> GetAllSellers()
        {
            var sellers = await _sellerRepository.GetAllSellers();
            if (sellers == null || !sellers.Any())
            {
                throw new NoEntriesInCollectionException("No sellers found.");
            }
            return _mapper.Map<ICollection<SellerProfileDTO>>(sellers);
        }
    }
}