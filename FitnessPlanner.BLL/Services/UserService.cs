using FitnessPlanner.DAL.Repositories;
using FitnessPlanner.BLL.DTOs.Users;
using FitnessPlanner.BLL.Mappings;

namespace FitnessPlanner.BLL.Services
{
    public class UserService
    {
        private readonly UserRepository _userRepository;

        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserReadDto>> GetAllAsync(int pageNumber,int pageSize)
        {
            (pageNumber, pageSize) = Paging.Normalize(pageNumber, pageSize);

            var users = await _userRepository.GetAllAsync(pageNumber, pageSize);

            return users.ToDtoList();
        }

        public async Task<UserReadDto> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {id} was not found.");
            }

            return user.ToDto();
        }

        public async Task<UserReadDto> CreateAsync(UserCreateDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                throw new InvalidOperationException($"A user with email {dto.Email} already exists.");
            }

            var user = dto.ToEntity();

            await _userRepository.AddAsync(user);

            return user.ToDto();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                throw new KeyNotFoundException( $"User with ID {id} was not found.");
            }

            await _userRepository.DeleteAsync(user);
        }
    }
}