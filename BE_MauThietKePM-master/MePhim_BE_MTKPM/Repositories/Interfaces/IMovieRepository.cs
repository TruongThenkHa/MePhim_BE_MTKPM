using MePhim_BE_MTKPM.Models;

namespace MePhim_BE_MTKPM.Repositories.Interfaces
{
    public interface IMovieRepository : IBaseRepository<Movie>
    {
        Task<Movie?> FindBySlugAsync(string slug);
        Task<List<Movie>> SearchAsync(string keyword);
        Task<List<Movie>> GetRecentAsync(int limit = 12);
    }
}