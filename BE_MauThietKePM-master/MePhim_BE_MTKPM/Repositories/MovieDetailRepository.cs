using MePhim_BE_MTKPM.Config.Database;
using MePhim_BE_MTKPM.Models;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MePhimBackend.Repositories
{
    public class MovieDetailRepository : IMovieDetailRepository
    {
        private readonly IMongoCollection<MovieDetail> _collection;

        public MovieDetailRepository()
        {
            var db = DatabaseConnection.Instance.Database;
            _collection = db.GetCollection<MovieDetail>("moviesDetail"); 
        }

        public async Task<(List<MovieDetail> Movies, long Total)> FindAllPagedAsync(
            int skip, int limit, string sortField = "modified.time", string sortOrder = "desc")
        {
            var sort = sortOrder == "asc"
                ? Builders<MovieDetail>.Sort.Ascending(sortField)
                : Builders<MovieDetail>.Sort.Descending(sortField);

            var total = await _collection.CountDocumentsAsync(Builders<MovieDetail>.Filter.Empty);
            var movies = await _collection.Find(Builders<MovieDetail>.Filter.Empty)
                .Sort(sort).Skip(skip).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<(List<MovieDetail> Movies, long Total)> SearchAsync(
            string keyword, int skip, int limit)
        {
            if (string.IsNullOrEmpty(keyword)) return (new List<MovieDetail>(), 0);

            var filter = Builders<MovieDetail>.Filter.Or(
                Builders<MovieDetail>.Filter.Regex(m => m.Name, new BsonRegularExpression(keyword, "i")),
                Builders<MovieDetail>.Filter.Regex(m => m.OriginName, new BsonRegularExpression(keyword, "i"))
            );

            var total = await _collection.CountDocumentsAsync(filter);
            var movies = await _collection.Find(filter)
                .Sort(Builders<MovieDetail>.Sort.Descending("modified.time"))
                .Skip(skip).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<(List<MovieDetail> Movies, long Total)> FindByYearAsync(
            int year, int skip, int limit, string sortField, string sortOrder)
        {
            var filter = Builders<MovieDetail>.Filter.Eq(m => m.Year, year);
            var sort = sortOrder == "asc"
                ? Builders<MovieDetail>.Sort.Ascending(sortField)
                : Builders<MovieDetail>.Sort.Descending(sortField);

            var total = await _collection.CountDocumentsAsync(filter);
            var movies = await _collection.Find(filter)
                .Sort(sort).Skip(skip).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<MovieDetail?> FindBySlugAsync(string slug)
        {
            var filter = Builders<MovieDetail>.Filter.Eq(m => m.Slug, slug);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public async Task<(List<MovieDetail> Movies, long Total)> FindByCategoryAsync(
            string categorySlug, int skip, int limit, string sortField, string sortOrder)
        {
            var filter = Builders<MovieDetail>.Filter.Eq("category.slug", categorySlug);
            var sort = sortOrder == "asc"
                ? Builders<MovieDetail>.Sort.Ascending(sortField)
                : Builders<MovieDetail>.Sort.Descending(sortField);

            var total = await _collection.CountDocumentsAsync(filter);
            var movies = await _collection.Find(filter)
                .Sort(sort).Skip(skip).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<(List<MovieDetail> Movies, long Total)> FindByCountryAsync(
            string countrySlug, int skip, int limit, string sortField, string sortOrder)
        {
            var filter = Builders<MovieDetail>.Filter.Eq("country.slug", countrySlug);
            var sort = sortOrder == "asc"
                ? Builders<MovieDetail>.Sort.Ascending(sortField)
                : Builders<MovieDetail>.Sort.Descending(sortField);

            var total = await _collection.CountDocumentsAsync(filter);
            var movies = await _collection.Find(filter)
                .Sort(sort).Skip(skip).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<(List<MovieDetail> Movies, long Total)> FindByActorAsync(
            string actorName, int skip, int limit)
        {
            var filter = Builders<MovieDetail>.Filter.AnyEq(m => m.Actor, actorName);
            var sort = Builders<MovieDetail>.Sort.Descending("modified.time");

            var total = await _collection.CountDocumentsAsync(filter);
            var movies = await _collection.Find(filter)
                .Sort(sort).Skip(skip).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<(List<MovieDetail> Movies, long Total)> FindRelatedAsync(
            string excludeSlug, List<string> categorySlugs, int limit)
        {
            var filter = Builders<MovieDetail>.Filter.And(
                Builders<MovieDetail>.Filter.Ne(m => m.Slug, excludeSlug),
                Builders<MovieDetail>.Filter.AnyIn("category.slug", categorySlugs)
            );
            var sort = Builders<MovieDetail>.Sort.Descending("modified.time");

            var total = await _collection.CountDocumentsAsync(filter);
            var movies = await _collection.Find(filter)
                .Sort(sort).Limit(limit).ToListAsync();

            return (movies, total);
        }

        public async Task<List<BsonDocument>> GetAllCategoriesAsync()
        {
            var pipeline = new BsonDocument[]
            {
                new("$unwind", "$category"),
                new("$group", new BsonDocument
                {
                    { "_id", "$category.id" },
                    { "name", new BsonDocument("$first", "$category.name") },
                    { "slug", new BsonDocument("$first", "$category.slug") },
                    { "count", new BsonDocument("$sum", 1) }
                }),
                new("$sort", new BsonDocument("count", -1))
            };

            return await _collection
                .Aggregate<BsonDocument>(PipelineDefinition<MovieDetail, BsonDocument>.Create(pipeline))
                .ToListAsync();
        }

        public async Task<List<BsonDocument>> GetAllCountriesAsync()
        {
            var pipeline = new BsonDocument[]
            {
                new("$unwind", "$country"),
                new("$group", new BsonDocument
                {
                    { "_id", "$country.id" },
                    { "name", new BsonDocument("$first", "$country.name") },
                    { "slug", new BsonDocument("$first", "$country.slug") },
                    { "count", new BsonDocument("$sum", 1) }
                }),
                new("$sort", new BsonDocument("count", -1))
            };

            return await _collection
                .Aggregate<BsonDocument>(PipelineDefinition<MovieDetail, BsonDocument>.Create(pipeline))
                .ToListAsync();
        }
    }
}