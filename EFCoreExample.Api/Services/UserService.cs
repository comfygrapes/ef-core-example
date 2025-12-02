using EFCoreExample.Api.Data;
using EFCoreExample.Api.DTOs.User;
using EFCoreExample.Api.Mappers;
using Microsoft.EntityFrameworkCore;

namespace EFCoreExample.Api.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseDto>> GetUsers();
        Task<UserResponseDto?> GetUserById(int id);
        Task<UserResponseDto> Create(UserRequestDto user);
        Task<UserResponseDto?> Update(int id, UserRequestDto user);
        Task<bool> Delete(int id);
    }

    public class UserService : IUserService
    {
        public UserService(AppDbContext context)
        {
            _context = context;
        }

        private readonly AppDbContext _context;

        public async Task<IEnumerable<UserResponseDto>> GetUsers()
        {
            var users = await _context.Users
                .AsNoTracking()
                .ToListAsync();

            return users.Select(u => u.ToResponseDto());
        }

        public async Task<UserResponseDto?> GetUserById(int id)
        {
            var user = await _context.Users
                .FindAsync(id);

            return user?.ToResponseDto();
        }

        public async Task<UserResponseDto> Create(UserRequestDto user)
        {
            var entry = await _context.Users.AddAsync(user.ToEntity());

            await _context.SaveChangesAsync();

            return entry.Entity.ToResponseDto();
        }

        public async Task<UserResponseDto?> Update(int id, UserRequestDto user)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null) return null;

            existingUser.Username = user.Username;  

            await _context.SaveChangesAsync();

            return existingUser.ToResponseDto();
        }

        public async Task<bool> Delete(int id)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null) return false;

            _context.Users.Remove(existingUser);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
