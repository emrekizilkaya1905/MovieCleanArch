using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Data;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Data.Movies;

public class MovieRepository(AppDbContext context)
    : GenericRepository<Movie, int>(context), IMovieRepository
{
    public Task<Movie?> GetWithActorsAsync(int id) =>
        Context.Movies.Include(movie => movie.Actors).Include(movie => movie.MovieActors)
            .FirstOrDefaultAsync(movie => movie.Id == id);
}


