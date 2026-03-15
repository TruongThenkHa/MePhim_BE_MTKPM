using System.Runtime.InteropServices;
using MePhim_BE_MTKPM.Config.Database;
using MePhim_BE_MTKPM.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MePhim_BE_MTKPM.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepository<T>
    {
        protected readonly IMongoCollection<T> _collection;

        protected BaseRepository(string collectionName)
        {
            var db = DatabaseConnection.Instance.Database;
            _collection = db.GetCollection<T>(collectionName);
        }

        public async Task<T?> CreateAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
            return entity;
        }

        public async Task<bool> DeleteByIdAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            var result = await _collection.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }

        public async Task<List<T>> FindAllAsync(object? filter = null)
        {
            return await _collection.Find(Builders<T>.Filter.Empty).ToListAsync();
        }

        public async Task<T?> FindByIdAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        public Task<T?> FindOneAsync(object filter)
        {
            throw new NotImplementedException("Override FindOneAsync tại subclass");
        }

        public async Task<bool> UpdateByIdAsync(string id, object data)
        {
            var filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            var update = new BsonDocumentUpdateDefinition<T>(new BsonDocument("$set", data.ToBsonDocument()));

            var result = await _collection.UpdateOneAsync(filter, update);

            return result.ModifiedCount > 0;
        }
    }
}
