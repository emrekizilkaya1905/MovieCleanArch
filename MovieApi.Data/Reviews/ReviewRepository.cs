using MovieApi.Core.Common;
using MovieApi.Data.Extensions;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
namespace MovieApi.Data.Reviews;
public class ReviewRepository(AppDbContext context) : GenericRepository<Review, int>(context), IReviewRepository
{
    public Task<int> CountByMovieAsync(int movieId) => Context.Reviews.CountAsync(review => review.MovieId == movieId);
    public Task<PagedResult<Review>> GetByMovieAsync(int movieId, PagingQuery query) =>
        Where(review => review.MovieId == movieId).OrderBy(review => review.Id).ToPagedResultAsync(query);
}