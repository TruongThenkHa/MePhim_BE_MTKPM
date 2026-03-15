using MePhim_BE_MTKPM.DTOs.Request.User;
using MePhim_BE_MTKPM.DTOs.Response.Common;
using MePhim_BE_MTKPM.DTOs.Response.User;
using MePhim_BE_MTKPM.Models;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MePhim_BE_MTKPM.Services.Interfaces;
using Microsoft.VisualBasic;

namespace MePhim_BE_MTKPM.Services
{
    public class UserService  : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<ApiResponse<UserResponse>> AddFavoriteAsync(string userId, string slug)
        {
            var user = await _userRepository.FindByIdAsync(userId);
            if (user == null) return ApiResponse<UserResponse>.Fail("Nguoi dung khong ton tai");

            if (user.ListFavorite.Contains(slug)) return ApiResponse<UserResponse>.Fail("Phim nay da ton tai");

            var success = await _userRepository.AddFavoriteAsync(userId, slug);

            if (!success) return ApiResponse<UserResponse>.Fail("Them khong thanh cong");

            user.ListFavorite.Add(slug);
                return ApiResponse<UserResponse>.Ok(MapToResponse(user), "Đã thêm vào yêu thích");
        }

        public async Task<ApiResponse<object>> DeleteAsync(string id)
        {
            var user = await _userRepository.FindByIdAsync(id);
            if(user == null) return ApiResponse<object>.Fail("Người dùng không tồn tại");
            var deleted = await _userRepository.DeleteByIdAsync(id);
            if (!deleted)
                return ApiResponse<object>.Fail("Xóa thất bại");
            return ApiResponse<object>.Ok(null!, "Xóa người dùng thành công");

        }

        public async Task<ApiResponse<List<UserResponse>>> GetAllAsync()
        {
            var users = await _userRepository.FindAllAsync();
            var result = users.Select(MapToResponse).ToList();
            return ApiResponse<List<UserResponse>>.Ok(result);
        }

        public async Task<ApiResponse<UserResponse>> GetByIdAsync(string id)
        {
            var user = await _userRepository.FindByIdAsync(id);
            if (user == null)
                return ApiResponse<UserResponse>.Fail("Nguoi dung khong ton tai");
            return ApiResponse<UserResponse>.Ok(MapToResponse(user));
        }

        public async Task<ApiResponse<UserResponse>> RemoveFavoriteAsync(string userId, string slug)
        {
            var user = await _userRepository.FindByIdAsync(userId);
                if (user == null) return ApiResponse<UserResponse>.Fail("nguoi dung khong ton tai");
                if (!user.ListFavorite.Contains(slug))

                return ApiResponse<UserResponse>.Fail("Phim không có trong danh sách yêu thích");
            var success = await _userRepository.RemoveFavoriteAsync(userId, slug);
            if (!success) return ApiResponse<UserResponse>.Fail("Xoa khong thanh cong");
                
                    user.ListFavorite.Remove(slug);
                return ApiResponse<UserResponse>.Ok(MapToResponse(user), "Đã xóa khỏi yêu thích");
        }

        public async Task<ApiResponse<UserResponse>> UpdateAsync(string id, UpdateUserRequest request)
        {
            var user = await _userRepository.FindByIdAsync(id);
            if (user == null)
                return ApiResponse<UserResponse>.Fail("Người dùng không tồn tại");

            var updateData = new
            {
                fullname = request.Fullname ?? user.Fullname,
                avatar = request.Avatar ?? user.Avatar,
                updatedAt = DateTime.UtcNow
            };

            var updated = await _userRepository.UpdateByIdAsync(id, updateData);
            if (!updated)
                return ApiResponse<UserResponse>.Fail("Cập nhật thất bại");

            user.Fullname = updateData.fullname;
            user.Avatar = updateData.avatar;
            return ApiResponse<UserResponse>.Ok(MapToResponse(user), "Cập nhật thành công");
        }

        private static UserResponse MapToResponse(User user) => new()
        {
            Id = user.Id!,
            Fullname = user.Fullname,
            Email = user.Email,
            Role = user.Role,
            Avatar = user.Avatar,
            ListFavorite = user.ListFavorite,
            CreatedAt = user.CreatedAt
        };
    }
}
