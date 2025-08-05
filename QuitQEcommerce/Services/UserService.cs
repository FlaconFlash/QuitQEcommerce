using AutoMapper;
using QuitQEcommerce.Exceptions;
using QuitQEcommerce.Interfaces;
using QuitQEcommerce.Models.DTOs.User;

namespace QuitQEcommerce.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<bool> DeleteUser(int userId)
        {
            var user = await _userRepository.Delete(userId);
            if (user == null)
            {
                throw new NoSuchEntityException($"User with ID {userId} not found.");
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
    }
}
