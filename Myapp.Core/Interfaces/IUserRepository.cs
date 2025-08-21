
using Myapp.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Myapp.Core.Interfaces
{
    public interface IUserRepository
    {
        Task<UserModel?> GetByIdAsync(int id);
        Task<IEnumerable<UserModel>> GetAllAsync();
        Task AddAsync(UserModel user);
        Task UpdateAsync(UserModel user);
        Task DeleteAsync(int id);

       
        Task<(UserModel? user, bool isValid)> ValidateUserCredentialsAsync(string email, string password);

   
        Task UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiry);
        Task<UserModel?> GetUserByRefreshTokenAsync(string refreshToken);
        Task<UserModel?> GetByEmailAsync(string email);
    }
}

