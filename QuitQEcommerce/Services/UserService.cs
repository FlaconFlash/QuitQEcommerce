using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.User;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QuitQEcommerce.Models;
using System;
using Microsoft.EntityFrameworkCore;

namespace QuitQEcommerce.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IAuthUserRepository _authUserRepository;
        private readonly IRepositoryDB<UserRole, int> _userRoleRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository,
                           ICartRepository cartRepository,
                           IOrderRepository orderRepository,
                           IAuthUserRepository authUserRepository,
                           IRepositoryDB<UserRole, int> userRoleRepository,
                           IMapper mapper)
        {
            _userRepository = userRepository;
            _cartRepository = cartRepository;
            _orderRepository = orderRepository;
            _authUserRepository = authUserRepository;
            _userRoleRepository = userRoleRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteUser(int userId)
        {
            // First, retrieve the user to be deleted.
            var user = await _userRepository.Get(userId);
            if (user == null)
            {
                throw new NoSuchEntityException($"User with ID {userId} not found.");
            }

            // Step 1: Delete associated Cart items
            var carts = await _cartRepository.GetCartByUserId(userId);
            foreach (var cart in carts)
            {
                await _cartRepository.Delete(cart.CartId);
            }

            // Step 2: Delete associated Orders
            var orders = await _orderRepository.GetOrdersByUserId(userId);
            foreach (var order in orders)
            {
                await _orderRepository.Delete(order.OrderId);
            }

            //deleteting the user
            var userRoles = await _userRoleRepository.GetQueryable().Where(ur => ur.UserId == userId).ToListAsync();
            foreach (var userRole in userRoles)
            {
                await _userRoleRepository.Delete(new object[] { userRole.UserId, userRole.RoleId });
            }

            // Step 4: Delete the AuthUser entry
            var authUser = await _authUserRepository.GetQueryable().FirstOrDefaultAsync(au => au.RefId == userId);
            if (authUser != null)
            {
                await _authUserRepository.Delete(authUser.Username);
            }

            // Step 5: Finally, delete the User record
            var deletedUser = await _userRepository.Delete(userId);
            if (deletedUser == null)
            {
                throw new Exception("Failed to delete user after clearing related data.");
            }

            return true;
        }

        public async Task<UserProfileDTO> GetUserProfile(int userId)
        {
            var user = await _userRepository.Get(userId);
            if (user == null)
            {
                throw new NoSuchEntityException($"User with ID {userId} not found.");
            }
            return _mapper.Map<UserProfileDTO>(user);
        }

        public async Task<UserProfileDTO> UpdateUserProfile(UpdateUserDTO userDTO)
        {
            var user = await _userRepository.Get(userDTO.UserId);
            if (user == null)
            {
                throw new NoSuchEntityException($"User with ID {userDTO.UserId} not found.");
            }

            // Map DTO to existing entity, only updating non-null properties
            _mapper.Map(userDTO, user);

            var updatedUser = await _userRepository.Update(user);
            if (updatedUser == null)
            {
                throw new Exception("Failed to update user profile.");
            }
            return _mapper.Map<UserProfileDTO>(updatedUser);
        }

        // NEW: Implementation for getting all users
        public async Task<ICollection<UserProfileDTO>> GetAllUsers()
        {
            var users = await _userRepository.GetAllUsers();
            if (users == null || !users.Any())
            {
                throw new NoEntriesInCollectionException("No users found.");
            }
            return _mapper.Map<ICollection<UserProfileDTO>>(users);
        }
    }
}