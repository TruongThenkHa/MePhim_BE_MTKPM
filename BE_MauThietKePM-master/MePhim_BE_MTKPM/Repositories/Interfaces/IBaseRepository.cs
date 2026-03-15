namespace MePhim_BE_MTKPM.Repositories.Interfaces
{
    public interface IBaseRepository<T>
    {
        Task<List<T>> FindAllAsync(object? filter = null);
        Task<T?> FindByIdAsync(string id);
        Task<T?> FindOneAsync(object filter);
        Task<T?> CreateAsync(T entity);
        Task<bool> UpdateByIdAsync(string id, object data);
        Task<bool> DeleteByIdAsync(string id);
    }
}