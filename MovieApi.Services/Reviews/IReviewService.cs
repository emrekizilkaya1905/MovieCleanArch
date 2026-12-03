using MovieApi.Services.Reviews.Create;

namespace MovieApi.Services.Reviews;

public interface IReviewService
{
    Task<ServiceResult<List<ReviewDto>>> GetByMovieAsync(int movieId);
    Task<ServiceResult<ReviewDto>> CreateAsync(int movieId, ReviewCreateDto request);
    Task<ServiceResult> DeleteAsync(int id);
}

