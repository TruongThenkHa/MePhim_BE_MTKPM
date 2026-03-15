using MongoDB.Driver;
using MePhim_BE_MTKPM.Models;

namespace MePhim_BE_MTKPM.Builders.Interfaces;

public interface IMovieQueryBuilder
{
    IMovieQueryBuilder WithKeyword(string keyword);
    IMovieQueryBuilder WithYear(int year);
    IMovieQueryBuilder WithCategory(string categorySlug);
    IMovieQueryBuilder WithCountry(string countrySlug);
    FilterDefinition<MovieDetail> Build();
}
