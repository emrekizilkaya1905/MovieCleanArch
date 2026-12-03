using MovieApi.Core.Entities;
using MovieApi.Core.DTOs.Movies;
namespace MovieApi.Core.DomainContracts;
public interface IMovieRepository : IGenericRepository<Movie, int>
{
    Task<Movie?> GetWithActorsAsync(int id);
    Task<List<Movie>> GetFilteredListAsync(string? genre = null, int? year = null, string? actor = null);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
}