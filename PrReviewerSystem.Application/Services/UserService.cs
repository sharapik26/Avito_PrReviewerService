using PrReviewerSystem.Application.DTOs;
using PrReviewerSystem.Application.Interfaces.IServices;
using PrReviewerSystem.Application.Interfaces.IRepositories;
using PrReviewerSystem.Domain.Entities;
using PrReviewerSystem.Domain.Exceptions;

namespace PrReviewerSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<UserDTO?> GetByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new UserNotFoundException(id);

            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                IsActive = user.IsActive
            };
        }

        public async Task<IEnumerable<UserDTO>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(user => new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                IsActive = user.IsActive
            });
        }

        public async Task<UserDTO> CreateAsync(string name, bool isActive)
        {
            var user = new User(name, isActive);
            await _userRepository.AddAsync(user);
            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                IsActive = user.IsActive
            };
        }

        public async Task<UserDTO> UpdateAsync(Guid id, string name, bool isActive)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new UserNotFoundException(id);

            user.Rename(name);
            if (isActive)
                user.Activate();
            else
                user.Deactivate();

            await _userRepository.UpdateAsync(user);

            return new UserDTO
            {
                Id = user.Id,
                Name = user.Name,
                IsActive = user.IsActive
            };
        }
        public async Task DeleteAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new UserNotFoundException(id);

            await _userRepository.DeleteAsync(user);
        }
    }
}
