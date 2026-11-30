using App.Domain.Entities;
namespace App.Application.Contracts.Persistence;

public interface IMovieRepository : IGenericRepository<Movie, int>
{
    Task<Movie?> GetWithActorsAsync(int id);
}

