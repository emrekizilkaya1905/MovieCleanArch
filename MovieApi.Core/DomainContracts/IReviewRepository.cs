using MovieApi.Core.Entities;
namespace MovieApi.Core.DomainContracts;
public interface IReviewRepository : IGenericRepository<Review, int>
{
    Task<List<Review>> GetByMovieAsync(int movieId);
}