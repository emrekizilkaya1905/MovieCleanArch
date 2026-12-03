using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Reviews;
using Microsoft.EntityFrameworkCore;
namespace MovieApi.Data.Movies;
public class MovieRepository(AppDbContext context) : GenericRepository<Movie, int>(context), IMovieRepository
{
    public Task<Movie?> GetWithActorsAsync(int id) =>
        Context.Movies.Include(movie => movie.Actors).Include(movie => movie.MovieActors)
            .FirstOrDefaultAsync(movie => movie.Id == id);
    public async Task<List<Movie>> GetFilteredListAsync(string? genre = null, int? year = null, string? actor = null)
    {
        var query = GetAll();

        if (!string.IsNullOrWhiteSpace(genre))
        {
            var genreFilter = genre.Trim();
            query = query.Where(movie => movie.Genre == genreFilter);
        }

        if (year.HasValue)
        {
            query = query.Where(movie => movie.Year == year.Value);
        }

        if (!string.IsNullOrWhiteSpace(actor))
        {
            var actorFilter = actor.Trim();
            query = query.Where(movie => movie.Actors.Any(person => person.Name.Contains(actorFilter)));
        }

        return await query.OrderBy(movie => movie.Id).ToListAsync();
    }
    public async Task<MovieDetailDto?> GetDetailsAsync(int id)
    {
        return await Where(movie => movie.Id == id)
            .Select(movie => new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration,
                Synopsis = movie.Details == null ? null : movie.Details.Synopsis,
                Language = movie.Details == null ? null : movie.Details.Language,
                Budget = movie.Details == null ? (decimal?)null : movie.Details.Budget,
                Actors = movie.MovieActors.OrderBy(link => link.ActorId).Select(link => new MovieActorDto
                {
                    Id = link.ActorId,
                    Name = link.Actor.Name,
                    BirthYear = link.Actor.BirthYear,
                    Role = link.Role
                }).ToList(),
                Reviews = movie.Reviews.OrderBy(review => review.Id).Select(review => new ReviewDto
                {
                    Id = review.Id,
                    MovieId = review.MovieId,
                    ReviewerName = review.ReviewerName,
                    Comment = review.Comment,
                    Rating = review.Rating
                }).ToList()
            }).FirstOrDefaultAsync();
    }
}
