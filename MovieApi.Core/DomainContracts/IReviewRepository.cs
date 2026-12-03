using MovieApi.Core.Common;
using MovieApi.Core.Entities;
namespace MovieApi.Core.DomainContracts;
public interface IReviewRepository : IGenericRepository<Review, int>
{
    Task<PagedResult<Review>> GetByMovieAsync(int movieId, PagingQuery query);
}