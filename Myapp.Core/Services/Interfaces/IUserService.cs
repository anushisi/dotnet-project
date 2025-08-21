using Myapp.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyApp.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserModel>> GetAllAsync();
        Task<UserModel?> GetByIdAsync(int id);
        Task RegisterAsync(UserModel user);

        // Login: returns JWT access token and refresh token
        Task<(string? accessToken, string? refreshToken)> LoginAsync(string email, string password);

        // Refresh Token: returns new access token if refresh token is valid
        Task<string?> RefreshAccessTokenAsync(string refreshToken);

        // Reset password
        Task<bool> ResetPasswordAsync(string email, string newPassword);

        Task UpdateAsync(UserModel user);
        Task DeleteAsync(int id);
    }
}
