using MePhim_BE_MTKPM.DTOs.Request.User;
using MePhim_BE_MTKPM.DTOs.Response.Common;
using MePhim_BE_MTKPM.DTOs.Response.User;

namespace MePhim_BE_MTKPM.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<UserResponse>> GetByIdAsync(string id);
        Task<ApiResponse<List<UserResponse>>> GetAllAsync();

        Task<ApiResponse<UserResponse>> UpdateAsync(string id, UpdateUserRequest request);

        Task<ApiResponse<object>> DeleteAsync(string id);
        Task<ApiResponse<UserResponse>> AddFavoriteAsync(string userId, string slug);


        Task<ApiResponse<UserResponse>> RemoveFavoriteAsync(string userId, string slug);

    }
}
