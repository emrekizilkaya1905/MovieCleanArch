using MovieApi.Core.Entities;
namespace MovieApi.Core.DomainContracts;

public interface IMovieRepository : IGenericRepository<Movie, int>
{
    Task<Movie?> GetWithActorsAsync(int id);
}

