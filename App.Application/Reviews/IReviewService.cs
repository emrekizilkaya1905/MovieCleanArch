using App.Application.Reviews.Create;

namespace App.Application.Reviews;

public interface IReviewService
{
    Task<ServiceResult<List<ReviewDto>>> GetByMovieAsync(int movieId);
    Task<ServiceResult<ReviewDto>> CreateAsync(int movieId, ReviewCreateDto request);
    Task<ServiceResult> DeleteAsync(int id);
}

