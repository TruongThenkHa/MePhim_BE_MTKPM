using MePhim_BE_MTKPM.Config.Database;
using MePhim_BE_MTKPM.Models;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MongoDB.Driver;

namespace MePhim_BE_MTKPM.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly IMongoCollection<Comment> _collection;

        public CommentRepository()
        {
            var db = DatabaseConnection.Instance.Database;
            _collection = db.GetCollection<Comment>("comments");
        }

        public async Task<Comment?> CreateAsync(Comment comment)
        {
            await _collection.InsertOneAsync(comment);
            return await _collection.Find(Builders<Comment>.Filter.Eq(c => c.Id, comment.Id)).FirstOrDefaultAsync();
        }

        public Task<bool> DeleteByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<Comment?> FindByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Comment>> FindByMovieAsync(string movieSlug, string? episodeSlug = null)
        {
            var filter = Builders<Comment>.Filter.Eq(c => c.MovieSlug, movieSlug);
            if (!string.IsNullOrEmpty(episodeSlug))
                filter &= Builders<Comment>.Filter.Eq(c => c.EpisodeSlug, episodeSlug);

            return await _collection.Find(filter)
                .SortByDescending(c => c.CreatedAt)
                .Limit(50)
                .ToListAsync();
        }

        public Task<bool> UpdateContentAsync(string id, string content)
        {
            throw new NotImplementedException();
        }
    }
}
