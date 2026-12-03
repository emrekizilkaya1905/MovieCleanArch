using MovieApi.Core.Common;
using MovieApi.Data.Extensions;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Reviews;
using Microsoft.EntityFrameworkCore;
namespace MovieApi.Data.Movies;
public class MovieRepository(AppDbContext context) : GenericRepository<Movie, int>(context), IMovieRepository
{
    public Task<bool> TitleExistsAsync(string title, int? excludedId = null)
    {
        var normalized = title.Trim().ToUpperInvariant();
        return Context.Movies.AnyAsync(movie => (!excludedId.HasValue || movie.Id != excludedId.Value)
            && movie.Title.Trim().ToUpper() == normalized);
    }
    public Task<int> ActorCountAsync(int movieId) => Context.MovieActors.CountAsync(link => link.MovieId == movieId);
    public override async ValueTask<Movie?> GetByIdAsync(int id) =>
        await Context.Movies.Include(movie => movie.Genre).Include(movie => movie.Details).FirstOrDefaultAsync(movie => movie.Id == id);
    public Task<Movie?> GetWithActorsAsync(int id) =>
        Context.Movies.Include(movie => movie.Genre).Include(movie => movie.Details).Include(movie => movie.Actors).Include(movie => movie.MovieActors)
            .FirstOrDefaultAsync(movie => movie.Id == id);
    public async Task<PagedResult<Movie>> GetFilteredListAsync(MovieQuery paging)
    {
        var query = GetAll().Include(movie => movie.Genre).AsQueryable();

        if (!string.IsNullOrWhiteSpace(paging.Genre))
        {
            var genreFilter = paging.Genre.Trim();
            query = query.Where(movie => movie.Genre.Name == genreFilter);
        }

        if (paging.Year.HasValue)
        {
            query = query.Where(movie => movie.Year == paging.Year.Value);
        }

        if (!string.IsNullOrWhiteSpace(paging.Actor))
        {
            var actorFilter = paging.Actor.Trim();
            query = query.Where(movie => movie.Actors.Any(person => person.Name.Contains(actorFilter)));
        }

        return await query.OrderBy(movie => movie.Id).ToPagedResultAsync(paging);
    }
    public async Task<MovieDetailDto?> GetDetailsAsync(int id)
    {
        return await Where(movie => movie.Id == id)
            .Select(movie => new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                GenreId = movie.GenreId,
                Genre = movie.Genre.Name,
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
