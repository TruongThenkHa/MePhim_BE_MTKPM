using MePhim_BE_MTKPM.DTOs.Request.Movie;
using MePhim_BE_MTKPM.DTOs.Response.Common;
using MePhim_BE_MTKPM.DTOs.Response.Movie;
using MePhim_BE_MTKPM.Models;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MePhim_BE_MTKPM.Services.Interfaces;

namespace MePhim_BE_MTKPM.Services
{
    public class MovieService  : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMovieDetailRepository _movieDetailRepository;

        public MovieService(IMovieRepository movieRepository, IMovieDetailRepository movieDetailRepository)
        {
            this._movieRepository = movieRepository;
            this._movieDetailRepository = movieDetailRepository;
        }
        //public 
        public async Task<ApiResponse<PagedMovieResponse>> GetAllAsync(MovieFilterRequest filter)
        {
            int skip = (filter.Page - 1) * filter.Limit;

            List<MovieDetail> movies;
            long total;

            // Chọn phương thức repository phù hợp với filter
            if (!string.IsNullOrEmpty(filter.Q))
            {
                // Tìm kiếm theo từ khóa
                (movies, total) = await _movieDetailRepository
                    .SearchAsync(filter.Q, skip, filter.Limit);
            }
            else if (!string.IsNullOrEmpty(filter.Category))
            {
                //loc theo the loai
                (movies, total) = await _movieDetailRepository
                .FindByCategoryAsync(filter.Category, skip, filter.Limit, filter.Sort, filter.Order);
            }
            else if (!string.IsNullOrEmpty(filter.Country))
            {
                //filter theo quoc gia
                // Lọc theo quốc gia
                (movies, total) = await _movieDetailRepository
                    .FindByCountryAsync(filter.Country, skip, filter.Limit,
                                        filter.Sort, filter.Order);
            }
            else if (filter.Year.HasValue)
            {
                // Lọc theo năm
                (movies, total) = await _movieDetailRepository
                    .FindByYearAsync(filter.Year.Value, skip, filter.Limit,
                                     filter.Sort, filter.Order);
            }
            else
            {
                // Không có filter → lấy tất cả có sắp xếp
                (movies, total) = await _movieDetailRepository
                    .FindAllPagedAsync(skip, filter.Limit, filter.Sort, filter.Order);
            }

            // Tính tổng số trang: ví dụ 100 phim / 24 per page = 5 trang (làm tròn lên)
            int totalPages = (int)Math.Ceiling((double)total / filter.Limit);

            var result = new PagedMovieResponse
            {
                Movies = movies.Select(m => MapMovieDetailToItemResponse(m)).ToList(),
                TotalItems = (int)total,
                TotalPages = totalPages,
                CurrentPage = filter.Page,
                Limit = filter.Limit
            };

            return ApiResponse<PagedMovieResponse>.Ok(result);
        }

        public async Task<ApiResponse<MovieDetailResponse>> GetBySlugAsync(string slug)
        {
            var movie = await _movieDetailRepository.FindBySlugAsync(slug);
            if (movie == null)
                return ApiResponse<MovieDetailResponse>.Fail("Phim ko ton tai");
            return ApiResponse<MovieDetailResponse>.Ok(MapToDetailResponse(movie));
        }

        public async Task<ApiResponse<List<MovieItemResponse>>> GetRecentAsync(int limit)
        {
            var movies = await _movieRepository.GetRecentAsync(limit);
            var result = movies.Select(MapToItemResponse).ToList();

            return ApiResponse<List<MovieItemResponse>>.Ok(result);
        }

        public async Task<ApiResponse<List<MovieItemResponse>>> SearchAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return ApiResponse<List<MovieItemResponse>>.Fail("Từ khóa không được để trống");

            var movies = await _movieRepository.SearchAsync(keyword);
            var result = movies.Select(MapToItemResponse).ToList();
            return ApiResponse<List<MovieItemResponse>>.Ok(result);
        }

        private static MovieItemResponse MapToItemResponse(Movie m) => new()
        {
            Id = m.Id,
            Name = m.Name ?? string.Empty,
            OriginName = m.OriginName ?? string.Empty,
            Slug = m.Slug ?? string.Empty,
            Year = m.Year,
            ThumbUrl = m.ThumbUrl,
            PosterUrl = m.PosterUrl,
            Quality = m.Quality,
            ModifiedTime = m.Modified?.Time
        };

        private static MovieItemResponse MapMovieDetailToItemResponse(MovieDetail m) => new()
        {
            Id = m.Id,
            Name = m.Name ?? string.Empty,
            OriginName = m.OriginName ?? string.Empty,
            Slug = m.Slug ?? string.Empty,
            Year = m.Year,
            ThumbUrl = m.ThumbUrl,
            PosterUrl = m.PosterUrl,
            Quality = m.Quality,
            ModifiedTime = m.Modified?.Time
        };
         private static MovieDetailResponse MapToDetailResponse(MovieDetail m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            OriginName = m.OriginName,
            Slug = m.Slug,
            Year = m.Year,
            ThumbUrl = m.ThumbUrl,
            PosterUrl = m.PosterUrl,
            Quality = m.Quality,
            Lang = m.Lang,
            Type = m.Type,
            View = m.View,
            Actor = m.Actor,
            Category = m.Category.Select(c => new CategoryItemResponse
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug
            }).ToList(),
            Country = m.Country.Select(c => new CategoryItemResponse
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug
            }).ToList(),
            VoteAverage = m.Tmdb?.VoteAverage,
            ModifiedTime = m.Modified?.Time
        };
    }
}
