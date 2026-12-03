using MovieApi.Core.Common;
using MovieApi.Core.Entities;
using MovieApi.Core.DTOs.Movies;
namespace MovieApi.Core.DomainContracts;
public interface IMovieRepository : IGenericRepository<Movie, int>
{
    Task<bool> TitleExistsAsync(string title, int? excludedId = null);
    Task<int> ActorCountAsync(int movieId);
    Task<Movie?> GetWithActorsAsync(int id);
    Task<PagedResult<Movie>> GetFilteredListAsync(MovieQuery query);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
}