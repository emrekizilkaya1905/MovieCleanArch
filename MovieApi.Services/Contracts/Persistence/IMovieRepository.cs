using MovieApi.Core.Entities;
namespace MovieApi.Services.Contracts.Persistence;

public interface IMovieRepository : IGenericRepository<Movie, int>
{
    Task<Movie?> GetWithActorsAsync(int id);
}

