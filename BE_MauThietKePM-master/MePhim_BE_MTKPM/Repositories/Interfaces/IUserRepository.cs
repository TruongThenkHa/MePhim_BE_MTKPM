using MePhim_BE_MTKPM.Models;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MongoDB.Bson;

namespace MePhim_BE_MTKPM.Repositories.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User?> FindByEmailAsync(string email);
        Task<User?> FindByRefreshTokenAsync(string refreshToken);
        Task<bool> UpdateRefreshTokenAsync(string userId, string refreshToken);
        Task<bool> ClearRefreshTokenAsync(string userId);
        Task<bool> AddFavoriteAsync(string userId, string slug);
        Task<bool> RemoveFavoriteAsync(string userId, string slug);
    }
}