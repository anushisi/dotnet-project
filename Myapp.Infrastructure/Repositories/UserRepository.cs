using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Myapp.Core.Interfaces;
using Myapp.Core.Models;
using Myapp.Infrastructure.Entities;
using Myapp.Infrastructure.Persistence;

namespace Myapp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ExpenseTrackerDbContext _context;
        private readonly IMapper _mapper;

        public UserRepository(ExpenseTrackerDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(UserModel userModel)
        {
            var entity = _mapper.Map<User>(userModel);
            await _context.Users.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Users.FindAsync(id);
            if (entity != null)
            {
                _context.Users.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<UserModel>> GetAllAsync()
        {
            var entities = await _context.Users.ToListAsync();
            return _mapper.Map<IEnumerable<UserModel>>(entities);
        }

        public async Task<UserModel?> GetByIdAsync(int id)
        {
            var entity = await _context.Users.FindAsync(id);
            return entity == null ? null : _mapper.Map<UserModel>(entity);
        }

        public async Task UpdateAsync(UserModel userModel)
        {
            var existingUser = await _context.Users.FindAsync(userModel.Id);
            if (existingUser == null) return;

            // Update only required fields
            existingUser.Username = userModel.Username;
            existingUser.Email = userModel.Email;
            existingUser.Password = userModel.Password;
            existingUser.RefreshToken = userModel.RefreshToken;
            existingUser.RefreshTokenExpiryTime = userModel.RefreshTokenExpiryTime;

            await _context.SaveChangesAsync();
        }

        public async Task<(UserModel?, bool)> ValidateUserCredentialsAsync(string email, string password)
        {
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (entity == null || !BCrypt.Net.BCrypt.Verify(password, entity.Password))
                return (null, false);

            return (_mapper.Map<UserModel>(entity), true);
        }

        public async Task UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiry)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = expiry;

            await _context.SaveChangesAsync();
        }

        public async Task<UserModel?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.RefreshToken == refreshToken &&
                u.RefreshTokenExpiryTime > DateTime.UtcNow);

            return user == null ? null : _mapper.Map<UserModel>(user);
        }

        public async Task<UserModel?> GetByEmailAsync(string email)
        {
            var entity = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            return entity == null ? null : _mapper.Map<UserModel>(entity);
        }
    }
}
