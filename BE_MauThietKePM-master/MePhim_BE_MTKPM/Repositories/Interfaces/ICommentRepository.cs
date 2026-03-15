using MePhim_BE_MTKPM.Models;

namespace MePhim_BE_MTKPM.Repositories.Interfaces
{
    public interface ICommentRepository
    {
        Task<Comment?> CreateAsync(Comment comment);
        Task<List<Comment>> FindByMovieAsync(string movieSlug, string? episodeSlug = null);
        Task<Comment?> FindByIdAsync(string id);
        Task<bool> UpdateContentAsync(string id, string content);
        Task<bool> DeleteByIdAsync(string id);
    }
}