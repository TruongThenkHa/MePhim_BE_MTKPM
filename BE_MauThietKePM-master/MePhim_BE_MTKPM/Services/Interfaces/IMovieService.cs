using MePhim_BE_MTKPM.DTOs.Request.Movie;
using MePhim_BE_MTKPM.DTOs.Response.Common;
using MePhim_BE_MTKPM.DTOs.Response.Movie;
using MePhim_BE_MTKPM.Models;

namespace MePhim_BE_MTKPM.Services.Interfaces
{
    public interface IMovieService
    {
        Task<ApiResponse<PagedMovieResponse>> GetAllAsync(MovieFilterRequest filter);
        Task<ApiResponse<MovieDetailResponse>> GetBySlugAsync(string slug);

        Task<ApiResponse<List<MovieItemResponse>>> GetRecentAsync(int limit);

        Task<ApiResponse<List<MovieItemResponse>>> SearchAsync(string keyword);

    }
}