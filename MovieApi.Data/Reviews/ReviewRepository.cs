using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
namespace MovieApi.Data.Reviews;
public class ReviewRepository(AppDbContext context) : GenericRepository<Review, int>(context), IReviewRepository
{
    public Task<List<Review>> GetByMovieAsync(int movieId) =>
        Where(review => review.MovieId == movieId).OrderBy(review => review.Id).ToListAsync();
}