using MongoDB.Driver;
using MePhim_BE_MTKPM.Models;

namespace MePhim_BE_MTKPM.Strategies.Interfaces;

public interface IMovieSortStrategy
{
    SortDefinition<Movie> GetSortDefinition();
}
