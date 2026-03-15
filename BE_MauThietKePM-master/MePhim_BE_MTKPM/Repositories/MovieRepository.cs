using MePhim_BE_MTKPM.Models;
using MePhim_BE_MTKPM.Repositories;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MongoDB.Driver;

namespace MePhim_BE_MTKPM.Repositories
{
    public class MovieRepository : BaseRepository<Movie>, IMovieRepository
    {
        public MovieRepository() : base("movies") { }

        public async Task<Movie?> FindBySlugAsync(string slug)
        {
            var filter = Builders<Movie>.Filter.Eq(m => m.Slug, slug);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<List<Movie>> SearchAsync(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return new List<Movie>();

            var filter = Builders<Movie>.Filter.Or(
                Builders<Movie>.Filter.Regex(m => m.Name, new MongoDB.Bson.BsonRegularExpression(keyword, "i")),
                Builders<Movie>.Filter.Regex(m => m.OriginName, new MongoDB.Bson.BsonRegularExpression(keyword, "i"))
            );

            return await _collection.Find(filter)
                .SortByDescending(m => m.Modified.Time)
                .ToListAsync();
        }

        public async Task<List<Movie>> GetRecentAsync(int limit = 12)
        {
            return await _collection.Find(Builders<Movie>.Filter.Empty)
                .SortByDescending(m => m.Modified.Time)
                .Limit(limit)
                .ToListAsync();
        }
    }
}