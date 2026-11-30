using App.Domain.Entities;
using App.Application.Contracts.Persistence;
using Microsoft.EntityFrameworkCore;

namespace App.Persistence.Movies;

public class MovieRepository(AppDbContext context)
    : GenericRepository<Movie, int>(context), IMovieRepository
{
    public Task<Movie?> GetWithActorsAsync(int id) =>
        Context.Movies.Include(movie => movie.Actors).Include(movie => movie.MovieActors)
            .FirstOrDefaultAsync(movie => movie.Id == id);
}


