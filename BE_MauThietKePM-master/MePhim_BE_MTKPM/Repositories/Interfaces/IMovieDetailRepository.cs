using MePhim_BE_MTKPM.Models;
using MongoDB.Bson;

namespace MePhim_BE_MTKPM.Repositories.Interfaces
{
    public interface IMovieDetailRepository
    {
        Task<(List<MovieDetail> Movies, long Total)> FindAllPagedAsync(
            int skip, int limit, string sortField = "modified.time", string sortOrder = "desc");

        Task<(List<MovieDetail> Movies, long Total)> SearchAsync(
            string keyword, int skip, int limit);

        Task<(List<MovieDetail> Movies, long Total)> FindByYearAsync(
            int year, int skip, int limit, string sortField, string sortOrder);

        Task<MovieDetail?> FindBySlugAsync(string slug);

        Task<(List<MovieDetail> Movies, long Total)> FindByCategoryAsync(
            string categorySlug, int skip, int limit, string sortField, string sortOrder);

        Task<(List<MovieDetail> Movies, long Total)> FindByCountryAsync(
            string countrySlug, int skip, int limit, string sortField, string sortOrder);

        Task<(List<MovieDetail> Movies, long Total)> FindByActorAsync(
            string actorName, int skip, int limit);

        Task<(List<MovieDetail> Movies, long Total)> FindRelatedAsync(
            string excludeSlug, List<string> categorySlugs, int limit);

        Task<List<BsonDocument>> GetAllCategoriesAsync();
        Task<List<BsonDocument>> GetAllCountriesAsync();
    }
}